using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Modelos
{
    public class Respuesta
    {
        [JsonPropertyName("Resultado")]
        public bool Resultado { get; set; }

        public const bool EXITO = true;
        public const bool ERROR = false;

        [JsonPropertyName("Mensaje")]
        public string? Mensaje { get; set; }

        [JsonPropertyName("Datos")]
        public JsonElement? Datos { get; set; }

        public Respuesta() { }
        private Respuesta(bool exito, string mensaje)
        {
            Resultado = exito;
            Mensaje = mensaje;
        }
        private Respuesta(bool exito, JsonElement datos)
        {
            Resultado = exito;
            Datos = datos;
        }
        private Respuesta(bool exito, string mensaje, JsonElement datos)
        {
            Resultado = exito;
            Mensaje = mensaje;
            Datos = datos;
        }

        public static Respuesta Exito(string mensaje)
        {
            return new Respuesta(EXITO, mensaje);
        }
        public static Respuesta Exito(JsonElement datos)
        {
            return new Respuesta(EXITO, datos);
        }
        public static Respuesta Exito(string mensaje, JsonElement datos)
        {
            return new Respuesta(EXITO, mensaje, datos);
        }

        public static Respuesta Error(string mensaje)
        {
            return new Respuesta(ERROR, mensaje);
        }
        public static Respuesta Error(JsonElement datos)
        {
            return new Respuesta(ERROR, datos);
        }
        public static Respuesta Error(string mensaje, JsonElement datos)
        {
            return new Respuesta(ERROR, mensaje, datos);
        }
    }
}
