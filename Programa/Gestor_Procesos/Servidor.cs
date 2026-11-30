using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using Modelos;

namespace Gestor_Procesos
{
    public class Servidor
    {
        private readonly string _nombreTuberia;
        private NamedPipeServerStream _pipeServer;
        private StreamReader _reader;
        private StreamWriter _writer;

        private BibliotecaContext _datos { get; set; }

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
            while (true)
            {
                try
                {
                    Console.WriteLine("[Servidor] Iniciado correctamente.\n");
                    EsperarCliente();
                    Peticion peticion = RecibirPeticion();
                    // RegistrarPeticion(peticion);
                    EnviarRespuesta(peticion);
                    _pipeServer.WaitForPipeDrain();
                }
                catch (IOException ex)
                {
                    Console.WriteLine($"Se perdio la conexión: {ex.Message}");
                }
                catch (InvalidDataException ex)
                {
                    EnviarDatos(Respuesta.Error(ex.Message));
                    Console.WriteLine($"Error en la petición: {ex.Message}");
                }
                catch (NotImplementedException ex)
                {
                    EnviarDatos(Respuesta.Error(ex.Message));
                    Console.WriteLine($"Error en la petición: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"fallo inexperado: {ex.Message}");
                }
                finally
                {
                    // SIEMPRE finalizamos el proceso liberando los recursos
                    CerrarRecursos();
                }
            }
        }

        /// <summary>
        /// Espera síncronamente a que un cliente realice una petición a nuestro servidor
        /// </summary>
        private void EsperarCliente()
        {
            _pipeServer = new NamedPipeServerStream(_nombreTuberia, PipeDirection.InOut);
            Console.WriteLine($"[Servidor] Esperando conexión en '{_nombreTuberia}'...");
            // Esperamos a que un cliente se conecte:
            _pipeServer.WaitForConnection();

            Console.WriteLine("[Servidor] Cliente conectado.\n");

            _reader = new StreamReader(_pipeServer);
            _writer = new StreamWriter(_pipeServer, leaveOpen: true) { AutoFlush = true };
            _datos = new BibliotecaContext();
        }

        private Peticion RecibirPeticion()
        {
            try
            {
                string jsonRecibido = _reader.ReadLine();

                if (string.IsNullOrEmpty(jsonRecibido))
                {
                    throw new InvalidDataException("[Servidor] ERROR: Peticion vacia.");
                }
                return JsonSerializer.Deserialize<Peticion>(jsonRecibido);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void EnviarRespuesta(Peticion peticion)
        {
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
                    var prestamos = _datos.Prestamos.ToList();
                    EnviarDatos(prestamos);
                    break;
                case Operacion.ListarEjemplaresDisponibles:
                    var ejemplaresDisponibles = _datos.Ejemplardisponibles.ToList();
                    EnviarDatos(ejemplaresDisponibles);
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
                    var prestamo = JsonSerializer.Deserialize<Prestamo>(peticion.Datos.ToString());
                    _datos.Prestamos.Add(prestamo);
                    _datos.SaveChanges();
                    break;
                case Operacion.Devolver:
                    if (peticion.Datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var prestamoDevolver = JsonSerializer.Deserialize<Prestamo>(peticion.Datos.ToString());
                    _datos.Prestamos.Update(prestamoDevolver);
                    _datos.SaveChanges();
                    break;
                case Operacion.Desconocida:
                    throw new InvalidDataException("[Servidor] ERROR: Operación desconocida.");
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Operación '{peticion.Operacion}' no implementada.");
            }
        }

        private void Listar(string entidad)
        {
            switch(entidad)
            {
                case "Autores":
                    var autores = _datos.Autores.ToList();
                    EnviarDatos(autores);
                    break;
                case "Ejemplares":
                    var ejemplares = _datos.Ejemplares.ToList();
                    EnviarDatos(ejemplares);
                    break;
                case "Libros":
                    var libros = _datos.Libros.ToList();
                    EnviarDatos(libros);
                    break;
                case "Socios":
                    var socios = _datos.Socios.ToList();
                    EnviarDatos(socios);
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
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
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString());
                    _datos.Autores.Add(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString());
                    _datos.Ejemplares.Add(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString());
                    _datos.Libros.Add(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString());
                    _datos.Socios.Add(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            EnviarDatos(Respuesta.Exito($"{entidad} agregado correctamente."));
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
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString());
                    _datos.Autores.Update(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString());
                    _datos.Ejemplares.Update(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString());
                    _datos.Libros.Update(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString());
                    _datos.Socios.Update(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            EnviarDatos(Respuesta.Exito($"{entidad} actualizado correctamente."));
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
                    var autor = JsonSerializer.Deserialize<Autor>(datos.ToString());
                    _datos.Autores.Remove(autor);
                    _datos.SaveChanges();
                    break;
                case "Ejemplar":
                case "Ejemplares":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var ejemplar = JsonSerializer.Deserialize<Ejemplar>(datos.ToString());
                    _datos.Ejemplares.Remove(ejemplar);
                    _datos.SaveChanges();
                    break;
                case "Libro":
                case "Libros":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var libro = JsonSerializer.Deserialize<Libro>(datos.ToString());
                    _datos.Libros.Remove(libro);
                    _datos.SaveChanges();
                    break;
                case "Socio":
                case "Socios":
                    if (datos == null)
                    {
                        throw new InvalidDataException("[Servidor] ERROR: Datos no definidos.");
                    }
                    var socio = JsonSerializer.Deserialize<Socio>(datos.ToString());
                    _datos.Socios.Remove(socio);
                    _datos.SaveChanges();
                    break;
                default:
                    throw new NotImplementedException($"[Servidor] ERROR: Entidad '{entidad}' no implementada.");
            }
            EnviarDatos(Respuesta.Exito($"{entidad} eliminado correctamente."));
        }

        /// <summary>
        /// Envia los datos a nuestro cliente
        /// </summary>
        /// <param name="lecturas"></param>
        private void EnviarDatos(Object datos)
        {
            try
            {
                string jsonParaEnviar = JsonSerializer.Serialize(datos);
                _writer.WriteLine(jsonParaEnviar);
                Console.WriteLine("[Servidor] Datos enviados al CLIENTE.");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Libera de memoria todos los elementos del servidor
        /// </summary>
        private void CerrarRecursos()
        {
            // Descartamos el contexto de datos:
            if (_datos != null) _datos.Dispose();
            // Cerramos nuestra via de escritura:
            if (_writer != null) _writer.Dispose();
            // Cerramos nuestra via de lectura:
            if (_reader != null) _reader.Dispose();
            // Cerramos el servidor de named pypes:
            if (_pipeServer != null) _pipeServer.Dispose();

            Console.WriteLine("[Servidor] Servidor cerrado.\n\n");
        }

        public void Detener()
        {
            CerrarRecursos();
        }
    }
}
