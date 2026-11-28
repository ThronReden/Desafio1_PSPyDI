using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Procesos.Models;

[Table("autor")]
public partial class Autor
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

    [Column("nacionalidad")]
    [StringLength(60)]
    public string Nacionalidad { get; set; } = null!;

    [InverseProperty("Autor")]
    public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
}
