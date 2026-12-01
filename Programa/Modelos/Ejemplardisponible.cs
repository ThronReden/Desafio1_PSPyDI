using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Modelos;

[Keyless]
public partial class Ejemplardisponible
{
    [Column("id")]
    public int Id { get; set; }

    [Column("libro_id")]
    public int LibroId { get; set; }

    [Column("titulo")]
    public string Titulo { get; set; } = null!;

    [Column("fecha_incorporacion", TypeName = "date")]
    public DateTime FechaIncorporacion { get; set; }
}
