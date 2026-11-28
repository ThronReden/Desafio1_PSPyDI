using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Procesos.Models;

[Table("libro")]
[Index("AutorId", Name = "fk_libro_autor")]
[Index("Isbn", Name = "isbn", IsUnique = true)]
public partial class Libro
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("titulo")]
    [StringLength(255)]
    public string Titulo { get; set; } = null!;

    [Column("autor_id")]
    public int AutorId { get; set; }

    [Column("isbn")]
    [StringLength(17)]
    public string? Isbn { get; set; }

    [Column("genero", TypeName = "enum('NOVELA','ENSAYO','POESIA','TEATRO','CIENCIA','HISTORIA','INFANTIL','OTRO')")]
    public string? Genero { get; set; }

    [Column("fecha_publicacion", TypeName = "date")]
    public DateTime FechaPublicacion { get; set; }

    [Column("edicion")]
    [StringLength(50)]
    public string? Edicion { get; set; }

    [Column("editorial")]
    [StringLength(100)]
    public string? Editorial { get; set; }

    [ForeignKey("AutorId")]
    [InverseProperty("Libros")]
    public virtual Autor Autor { get; set; } = null!;

    [InverseProperty("Libro")]
    public virtual ICollection<Ejemplar> Ejemplars { get; set; } = new List<Ejemplar>();
}
