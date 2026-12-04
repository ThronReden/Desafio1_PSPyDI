using Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Windows;

namespace Parte_Visual
{
    public class Cliente
    {
        private readonly string _nombreTuberia;
        private NamedPipeClientStream _pipeClient;
        private StreamReader _reader;
        private StreamWriter _writer;
        private static readonly JsonSerializerOptions _opcionesRecibir = new()
        {
            PropertyNameCaseInsensitive = true,
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };
        private static readonly JsonSerializerOptions _opcionesEnvio = new()
        {
            PropertyNameCaseInsensitive = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
        {
            ti =>
            {
                if (ti.Kind != JsonTypeInfoKind.Object) return;
                foreach (var p in ti.Properties.ToList())
                    if (p.AttributeProvider?.IsDefined(typeof(InversePropertyAttribute), true) == true)
                        ti.Properties.Remove(p);
            }
        }
            }
        };

        // COSAS PARA COMUNICACION CON UIs
        public event Action<string> Mensaje;
        private void Log(string texto) => Mensaje?.Invoke(texto.Trim());
        private static void EnUI(Action accion) =>
            Application.Current.Dispatcher?.Invoke(accion);

        public Cliente()
        {
            _nombreTuberia = NombreTuberia.NOMBRE_TUBERIA;
        }

        private Respuesta PedirAlServidor(Peticion peticion)
        {
            try
            {
                Conectar();
                EnviarPeticion(peticion);
                return RecibirRespuesta();
            }
            catch (TimeoutException)
            {
                Log("[Cliente] ERROR: tiempo de espera agotado.");
                return Respuesta.Error("No se pudo conectar con el servidor.");
            }
            catch (IOException ex)
            {
                Log($"[Cliente] ERROR de comunicación: {ex.Message}");
                return Respuesta.Error("Se perdió la comunicación con el servidor.");
            }
            catch (InvalidDataException ex)
            {
                Log(ex.Message);
                return Respuesta.Error("El servidor devolvió una respuesta vacía o no válida.");
            }
            catch (JsonException ex)
            {
                Log($"[Cliente] ERROR JSON: {ex.Message}");
                return Respuesta.Error("No se pudo interpretar la respuesta del servidor.");
            }
            finally
            {
                CerrarRecursos();
            }
        }

        private Respuesta PedirAlServidor(Operacion Operacion, string? Entidad = null, object? Datos = null) =>
            PedirAlServidor(new Peticion
            {
                Operacion = Operacion,
                Entidad = Entidad,
                Datos = Datos == null ? null : JsonSerializer.SerializeToElement(Datos, _opcionesEnvio)
            });

        private void Conectar()
        {
            _pipeClient = new NamedPipeClientStream(".", _nombreTuberia, PipeDirection.InOut);
            Log($"[Cliente] Conectando a '{_nombreTuberia}'...");

            // Intentar conectar sincronamente con un límite de 10 segundos
            // para evitar bloqueos indefinidos:
            _pipeClient.Connect(10000);
            Log("[Cliente] Conectado.\n");

            _reader = new StreamReader(_pipeClient, leaveOpen: true);
            _writer = new StreamWriter(_pipeClient, leaveOpen: true) { AutoFlush = true };
        }

        private void EnviarPeticion(Peticion peticion)
        {
            string jsonParaEnviar = JsonSerializer.Serialize(peticion, _opcionesEnvio);
            _writer.WriteLine(jsonParaEnviar);
            Log("[Cliente] Petición enviada al SERVIDOR.");
        }

        private Respuesta RecibirRespuesta()
        {
            string jsonRecibido = _reader.ReadLine();

            if (string.IsNullOrEmpty(jsonRecibido))
            {
                throw new InvalidDataException("[Cliente] ERROR: Respuesta vacia.");
            }
            Log("[Cliente] Respuesta recibida del SERVIDOR.");
            return JsonSerializer.Deserialize<Respuesta>(jsonRecibido, _opcionesRecibir)
                ?? throw new InvalidDataException("[Cliente] ERROR: Respuesta nula.");
        }

        private List<T> ObtenerLista<T>(Respuesta respuesta)
        {
            if(respuesta.Resultado == Respuesta.ERROR)
            {
                Log($"[Cliente] ERROR: {respuesta.Mensaje}");
                return new List<T>();
            }
            if (respuesta.Datos is not JsonElement json)
                return new List<T>();
            return json.Deserialize<List<T>>(_opcionesRecibir) ?? new List<T>();
        }

        public List<Autor> ListarAutores() =>
            ObtenerLista<Autor>(PedirAlServidor(Operacion.Listar, "Autores"));
        public List<Ejemplar> ListarEjemplares() =>
            ObtenerLista<Ejemplar>(PedirAlServidor(Operacion.Listar, "Ejemplares"));
        public List<Libro> ListarLibros() =>
            ObtenerLista<Libro>(PedirAlServidor(Operacion.Listar, "Libros"));
        public List<Socio> ListarSocios() =>
            ObtenerLista<Socio>(PedirAlServidor(Operacion.Listar, "Socios"));
        public List<Prestamo> ListarPrestamos() =>
            ObtenerLista<Prestamo>(PedirAlServidor(Operacion.ListarPrestamos));
        public List<Ejemplardisponible> ListarEjemplaresDisponibles() =>
            ObtenerLista<Ejemplardisponible>(PedirAlServidor(Operacion.ListarEjemplaresDisponibles));
        
        public Respuesta AgregarAutor(Autor autor) =>
            PedirAlServidor(Operacion.Agregar, "Autor", autor);
        public Respuesta AgregarEjemplar(Ejemplar ejemplar) =>
            PedirAlServidor(Operacion.Agregar, "Ejemplar", ejemplar);
        public Respuesta AgregarLibro(Libro libro) =>
            PedirAlServidor(Operacion.Agregar, "Libro", libro);
        public Respuesta AgregarSocio(Socio socio) =>
            PedirAlServidor(Operacion.Agregar, "Socio", socio);

        public Respuesta ActualizarAutor(Autor autor) =>
            PedirAlServidor(Operacion.Actualizar, "Autor", autor);
        public Respuesta ActualizarEjemplar(Ejemplar ejemplar) =>
            PedirAlServidor(Operacion.Actualizar, "Ejemplar", ejemplar);
        public Respuesta ActualizarLibro(Libro libro) =>
            PedirAlServidor(Operacion.Actualizar, "Libro", libro);
        public Respuesta ActualizarSocio(Socio socio) =>
            PedirAlServidor(Operacion.Actualizar, "Socio", socio);

        public Respuesta EliminarAutor(Autor autor) =>
            PedirAlServidor(Operacion.Eliminar, "Autor", autor);
        public Respuesta EliminarEjemplar(Ejemplar ejemplar) =>
            PedirAlServidor(Operacion.Eliminar, "Ejemplar", ejemplar);
        public Respuesta EliminarLibro(Libro libro) =>
            PedirAlServidor(Operacion.Eliminar, "Libro", libro);
        public Respuesta EliminarSocio(Socio socio) =>
            PedirAlServidor(Operacion.Eliminar, "Socio", socio);

        public Respuesta Prestar(Prestamo prestamo) =>
            PedirAlServidor(Operacion.Prestar, "Prestamo", prestamo);
        public Respuesta Devolver(Prestamo prestamo) =>
            PedirAlServidor(Operacion.Devolver, "Prestamo", prestamo);


        private void CerrarRecursos()
        {
            // Si el cliente sigue conectado, esperamos a que termine de leer:
            try { if (_pipeClient != null && _pipeClient.IsConnected) _pipeClient.WaitForPipeDrain(); }
            catch (IOException) { }
            catch (ObjectDisposedException) { }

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
            if (_pipeClient != null)
            {
                _pipeClient.Dispose();
                _pipeClient = null;
            }
        }

        private static Cliente _instance = new Cliente();
        public static Cliente Instance()
        {
            return _instance;
        }
    }
}
