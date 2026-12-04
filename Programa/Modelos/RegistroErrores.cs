using System;
using System.Collections.Generic;
using System.Text;

namespace Modelos
{
    public class RegistroErrores
    {
        private static readonly string _carpeta = Path.Combine(AppContext.BaseDirectory, "logs");


        public static void Escribir(string origen, string mensaje, Exception? ex = null)
        {
            try
            {
                Directory.CreateDirectory(_carpeta);
                string archivo = Path.Combine(_carpeta, $"errores_{DateTime.Now:yyyy-MM-dd}.log");

                var sb = new StringBuilder();
                sb.Append($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{origen}] {mensaje}");
                if (ex != null) sb.AppendLine().Append(ex);
                sb.AppendLine();

                File.AppendAllText(archivo, sb.ToString(), Encoding.UTF8);
            }
            catch { /* el log nunca debe tumbar la aplicación */ }
        }
    }
}
