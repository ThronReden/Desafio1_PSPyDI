using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Procesos.Models;

[Table("socio")]
public partial class Socio
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [Column("apellidos")]
    [StringLength(150)]
    public string Apellidos { get; set; } = null!;

    [Column("fecha_nacimiento", TypeName = "date")]
    public DateTime FechaNacimiento { get; set; }

    [InverseProperty("Socio")]
    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
