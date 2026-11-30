using System;
using System.Collections.Generic;
using System.Text;

namespace Modelos
{
    public class Respuesta
    {
        public bool Resultado { get; set; }

        public const bool EXITO = true;
        public const bool ERROR = false;

        public string? Mensaje { get; set; }

        public Respuesta(bool exito, string mensaje)
        {
            Resultado = exito;
            Mensaje = mensaje;
        }

        public static Respuesta Exito(string mensaje)
        {
            return new Respuesta(EXITO, mensaje);
        }

        public static Respuesta Error(string mensaje)
        {
            return new Respuesta(ERROR, mensaje);
        }
    }
}
