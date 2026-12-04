using Microsoft.EntityFrameworkCore;
using Modelos;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace Gestor_Procesos
{
    public class Servidor
    {
        private readonly string _nombreTuberia;
        private NamedPipeServerStream _pipeServer;
        private StreamReader _reader;
        private StreamWriter _writer;
        private BibliotecaContext _datos { get; set; }
        private CancellationTokenSource _cts;
        private static readonly JsonSerializerOptions _opciones = new()
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        // COSAS PARA COMUNICACION CON UIs
        public ObservableCollection<Peticion> _registroPeticiones { get; set; }
        public ObservableCollection<Respuesta> _registroRespuestas { get; set; }
        public event Action<string> Mensaje;
        private void Log(string texto) => Mensaje?.Invoke(texto.Trim());
        private static void EnUI(Action accion) =>
            Application.Current.Dispatcher?.Invoke(accion);

        public Servidor()
        {
            _nombreTuberia = NombreTuberia.NOMBRE_TUBERIA;
        }
        /// <summary>
        /// Constructor básico, solo necesita de un nombre para la tubería.
        /// </summary>
        /// <param name="nombreTuberia"></param>
        public Servidor(string nombreTuberia)
        {
            _nombreTuberia = nombreTuberia;
        }

        /// <summary>
        /// Inicia el proceso y realiza las comunicaciones pertinentes
        /// </summary>
        public void Iniciar()
        {
            _registroPeticiones = new ObservableCollection<Peticion>();
            _registroRespuestas = new ObservableCollection<Respuesta>();
            _cts = new CancellationTokenSource();
            Log("[Servidor] Iniciado correctamente.\n");
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    EsperarCliente();
                    Peticion peticion = RecibirPeticion();
                    EnUI(() => _registroPeticiones.Add(peticion));
                    // RegistrarPeticion(peticion);
                    EnviarRespuesta(peticion);
                }
                catch (IOException ex)
                {
                    IntentarResponderError($"Error de conexión con el servidor: {ex.Message}");
                    LogError($"[Servidor] Se perdio la conexión", ex);
                    Thread.Sleep(300);
                }
                catch (InvalidDataException ex)
                {
                    IntentarResponderError(ex.Message);
                    LogError($"[Servidor] Error en la petición", ex);
                }
                catch (NotImplementedException ex)
                {
                    IntentarResponderError(ex.Message);
                    LogError($"[Servidor] Error en la petición", ex);
                }
                catch (JsonException ex)
                {
                    IntentarResponderError(ex.Message);
                    LogError($"[Servidor] Error en la petición", ex);
                }
                catch (DbUpdateException ex)
                {
                    IntentarResponderError($"Error de la base de datos: {ex.InnerException?.Message ?? ex.Message}");
                    LogError($"[Servidor] Error en la petición", ex);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    IntentarResponderError($"Fallo inesperado: {ex.Message}");
                    LogError($"[Servidor] Fallo inesperado", ex);
                }
                finally
                {
                    // SIEMPRE finalizamos el proceso liberando los recursos
                    CerrarRecursos();
                }
            }
            _cts.Dispose();
            Log("[Servidor] Detenido. Tubería cerrada.");
        }

        private void IntentarResponderError(string mensaje)
        {
            try
            {
                Respuesta respuesta = Respuesta.Error(mensaje);
                EnUI(() => _registroRespuestas.Add(respuesta));
                EnviarDatos(respuesta);
            }
            catch (Exception innerEx)
            {
                Log($"[Servidor] Error al intentar responder al cliente: {innerEx.Message}");
            }
        }

        private void LogError(string texto, Exception ex)
        {
            Log($"{texto}: {ex.Message}");
            RegistroErrores.Escribir("Servidor", texto, ex);
        }

        /// <summary>
        /// Espera síncronamente a que un cliente realice una petición a nuestro servidor
        /// </summary>
        private void EsperarCliente()
        {
            // Servidor con un solo cliente a la vez:
            _pipeServer = new NamedPipeServerStream(_nombreTuberia, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
            Log($"[Servidor] Esperando conexión en '{_nombreTuberia}'...");
            // Esperamos a que un cliente se conecte:
            _pipeServer.WaitForConnectionAsync(_cts.Token).GetAwaiter().GetResult();
            Log("[Servidor] Cliente conectado.\n");

            _reader = new StreamReader(_pipeServer);
            _writer = new StreamWriter(_pipeServer, leaveOpen: true) { AutoFlush = true };
            _datos = new BibliotecaContext();
        }

        private Peticion RecibirPeticion()
        {
            string jsonRecibido = _reader.ReadLine();

            if (string.IsNullOrEmpty(jsonRecibido))
            {
                throw new InvalidDataException("[Servidor] ERROR: Peticion vacia.");
            }
            return JsonSerializer.Deserialize<Peticion>(jsonRecibido, _opciones)
                ?? throw new InvalidDataException("[Servidor] ERROR: Peticion nula.");
        }

        private void EnviarRespuesta(Peticion peticion)
        {
            Respuesta respuesta = null;
            switch (peticion.Operacion)
            {
                case Operacion.Listar:
                    if (string.IsNullOrEmpty(peticion.Entidad))
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Entidad no definida.");
                    }
                    Listar(peticion.Entidad);
                    break;
                case Operacion.ListarPrestamos:
                    var prestamos = _datos.Prestamos.Include(p => p.Socio).Include(p => p.Ejemplar).ThenInclude(e => e.Libro).ToList();
                    respuesta = Respuesta.Exito("Prestamos listados correctamente.", JsonSerializer.SerializeToElement(prestamos, _opciones));
                    break;
                case Operacion.ListarEjemplaresDisponibles:
                    var ejemplaresDisponibles = _datos.Ejemplardisponibles.ToList();
                    respuesta = Respuesta.Exito("Ejemplares disponibles listados correctamente.", JsonSerializer.SerializeToElement(ejemplaresDisponibles, _opciones));
                    break;
                case Operacion.Agregar:
                    if (string.IsNullOrEmpty(peticion.Entidad))
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Entidad no definida.");
                    }
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    Agregar(peticion.Entidad, peticion.Datos);
                    break;
                case Operacion.Actualizar:
                    if (string.IsNullOrEmpty(peticion.Entidad))
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Entidad no definida.");
                    }
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    Actualizar(peticion.Entidad, peticion.Datos);
                    break;
                case Operacion.Eliminar:
                    if (string.IsNullOrEmpty(peticion.Entidad))
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Entidad no definida.");
                    }
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos a eliminar no definidos.");
                    }
                    Eliminar(peticion.Entidad, peticion.Datos);
                    break;
                case Operacion.Prestar:
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var prestamo = JsonSerializer.Deserialize<Prestamo>(peticion.Datos.ToString(), _opciones);
                    _datos.Prestamos.Add(prestamo);
                    _datos.SaveChanges();
                    respuesta = Respuesta.Exito("Prestamo realizado correctamente.");
                    break;
                case Operacion.Devolver:
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var prestamoDevolver = JsonSerializer.Deserialize<Prestamo>(peticion.Datos.ToString(), _opciones);
                    _datos.Prestamos.Update(prestamoDevolver);
                    _datos.SaveChanges();
                    respuesta = Respuesta.Exito("Prestamo devuelto correctamente.");
                    break;
                case Operacion.Desconocida:
                    throw new InvalidDataException("[Servidor] ERROR: Operación desconocida.");
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Operación '{peticion.Operacion}' no implementada.");
            }
            if (respuesta != null)
            {
                EnUI(() => _registroRespuestas.Add(respuesta));
                EnviarDatos(respuesta);
            }
        }

        private void Listar(string entidad)
        {
            Respuesta respuesta = null;
            switch (entidad)
            {
                case "Autor":
                case "Autores":
                    var autores = _datos.Autores.ToList();
                    respuesta = Respuesta.Exito("Autores listados correctamente.", JsonSerializer.SerializeToElement(autores, _opciones));
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    var ejemplares = _datos.Ejemplares.Include(e => e.Libro).Include(e => e.Prestamos).ToList();
                    respuesta = Respuesta.Exito("Ejemplares listados correctamente.", JsonSerializer.SerializeToElement(ejemplares, _opciones));
                    break;
                case "Libro":
                case "Libros":
                    var libros = _datos.Libros.Include(l => l.Autor).ToList();
                    respuesta = Respuesta.Exito("Libros listados correctamente.", JsonSerializer.SerializeToElement(libros, _opciones));
                    break;
                case "Socio":
                case "Socios":
                    var socios = _datos.Socios.ToList();
                    respuesta = Respuesta.Exito("Socios listados correctamente.", JsonSerializer.SerializeToElement(socios, _opciones));
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            if (respuesta != null)
            {
                EnUI(() => _registroRespuestas.Add(respuesta));
                EnviarDatos(respuesta);
            }
        }

        private void Agregar(string entidad, JsonElement? datos)
        {
            switch (entidad)
            {
                case "Autor":
                case "Autores":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString(), _opciones);
                    _datos.Autores.Add(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString(), _opciones);
                    _datos.Ejemplares.Add(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString(), _opciones);
                    _datos.Libros.Add(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString(), _opciones);
                    _datos.Socios.Add(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            Respuesta respuesta = Respuesta.Exito($"{entidad} agregado correctamente.");
            EnUI(() => _registroRespuestas.Add(respuesta));
            EnviarDatos(respuesta);
        }

        private void Actualizar(string entidad, JsonElement? datos)
        {
            switch (entidad)
            {
                case "Autor":
                case "Autores":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString(), _opciones);
                    _datos.Autores.Update(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString(), _opciones);
                    _datos.Ejemplares.Update(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString(), _opciones);
                    _datos.Libros.Update(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString(), _opciones);
                    _datos.Socios.Update(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            Respuesta respuesta = Respuesta.Exito($"{entidad} actualizado correctamente.");
            EnUI(() => _registroRespuestas.Add(respuesta));
            EnviarDatos(respuesta);
        }

        private void Eliminar(string entidad, JsonElement? datos)
        {
            switch (entidad)
            {
                case "Autor":
                case "Autores":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString(), _opciones);
                    _datos.Autores.Remove(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString(), _opciones);
                    _datos.Ejemplares.Remove(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString(), _opciones);
                    _datos.Libros.Remove(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString(), _opciones);
                    _datos.Socios.Remove(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            Respuesta respuesta = Respuesta.Exito($"{entidad} eliminado correctamente.");
            EnUI(() => _registroRespuestas.Add(respuesta));
            EnviarDatos(respuesta);
        }

        /// <summary>
        /// Envia los datos a nuestro cliente
        /// </summary>
        /// <param name="lecturas"></param>
        private void EnviarDatos(Respuesta respuesta)
        {
            string jsonParaEnviar = JsonSerializer.Serialize(respuesta, _opciones);
            _writer.WriteLine(jsonParaEnviar);
            Log("[Servidor] Datos enviados al cliente.");
        }

        /// <summary>
        /// Libera de memoria todos los elementos del servidor
        /// </summary>
        private void CerrarRecursos()
        {
            // Si el cliente sigue conectado, esperamos a que termine de leer:
            try { if (_pipeServer != null && _pipeServer.IsConnected) _pipeServer.WaitForPipeDrain(); }
            catch (IOException) { }
            catch (ObjectDisposedException) { }

            // Descartamos el contexto de la base de datos:
            if (_datos != null)
            {
                _datos.Dispose();
                _datos = null;
            }

            // Cerramos nuestra via de escritura:
            if (_writer != null)
            {
                try { _writer.Dispose(); }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
                finally { _writer = null; }
            }

            // Cerramos nuestra via de lectura:
            if (_reader != null)
            {
                try { _reader.Dispose(); }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
                finally { _reader = null; }
            }

            // Cerramos el servidor de named pipes:
            if (_pipeServer != null)
            {
                _pipeServer.Dispose();
                _pipeServer = null;
            }
        }

        public void Detener()
        {
            Log("[Servidor] Deteniendo...");
            _cts?.Cancel();
        }

    }
}
