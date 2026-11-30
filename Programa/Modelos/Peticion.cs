using System.Text.Json;
using System.Text.Json.Serialization;

namespace Modelos
{
    public class Peticion
    {
        [JsonPropertyName("Operacion")]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Operacion Operacion { get; set; }

        [JsonPropertyName("Entidad")]
        public string? Entidad { get; set; }

        [JsonPropertyName("Datos")]
        public JsonElement? Datos { get; set; }
    }

    public enum Operacion
    {
        Desconocida = 0,
        Listar, Agregar, Actualizar, Eliminar,
        ListarPrestamos, ListarEjemplaresDisponibles,
        Prestar, Devolver
    }

    public class NombreTuberia
    {
        public const string NOMBRE_TUBERIA = "Tuberia_Biblioteca_Desafio";
    }
}