using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Modelos
{
    public partial class Autor
    {
        [NotMapped]
        [JsonIgnore]
        public string NombreCompleto => $"{Nombre} {Apellidos}";
    }

    public partial class Socio
    {
        [NotMapped]
        [JsonIgnore]
        public string NombreCompleto => $"{Nombre} {Apellidos}";
    }
    public partial class Ejemplar
    {
        [NotMapped, JsonIgnore]
        public bool Disponible => !Prestamos.Any(p => p.FechaEntrega == null);
    }

    public partial class Prestamo
    {
        [NotMapped, JsonIgnore]
        public string Estado => FechaEntrega != null ? "Devuelto"
            : FechaEsperada.Date < DateTime.Today ? "Retrasado" : "Prestado";
    }
}
