using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Procesos.Models;

[Table("ejemplar")]
[Index("LibroId", Name = "fk_ejemplar_libro")]
public partial class Ejemplar
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("libro_id")]
    public int LibroId { get; set; }

    [Column("fecha_incorporacion", TypeName = "date")]
    public DateTime FechaIncorporacion { get; set; }

    [ForeignKey("LibroId")]
    [InverseProperty("Ejemplars")]
    public virtual Libro Libro { get; set; } = null!;

    [InverseProperty("Ejemplar")]
    public virtual ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
}
