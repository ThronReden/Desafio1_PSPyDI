using System;
using System.Collections.Generic;
using System.Text;

namespace Modelos
{
    public class Respuesta
    {
        public bool resultado { get; set; }

        public static bool EXITO { get; } = true;
        public static bool ERROR { get; } = false;

        public string Mensaje { get; set; }

        public Respuesta(bool exito, string mensaje)
        {
            resultado = exito;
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
