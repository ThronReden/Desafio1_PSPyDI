using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Gestor_Procesos.Models;

[Table("prestamo")]
[Index("EjemplarId", Name = "fk_prestamo_ejemplar")]
[Index("SocioId", Name = "fk_prestamo_socio")]
[Index("EjemplarActivo", Name = "uq_prestamo_ejemplar_activo", IsUnique = true)]
public partial class Prestamo
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("ejemplar_id")]
    public int EjemplarId { get; set; }

    [Column("socio_id")]
    public int SocioId { get; set; }

    [Column("fecha_prestamo", TypeName = "date")]
    public DateTime FechaPrestamo { get; set; }

    [Column("fecha_esperada", TypeName = "date")]
    public DateTime FechaEsperada { get; set; }

    [Column("fecha_entrega", TypeName = "date")]
    public DateTime? FechaEntrega { get; set; }

    [Column("ejemplar_activo")]
    public int? EjemplarActivo { get; set; }

    [ForeignKey("EjemplarId")]
    [InverseProperty("Prestamos")]
    public virtual Ejemplar Ejemplar { get; set; } = null!;

    [ForeignKey("SocioId")]
    [InverseProperty("Prestamos")]
    public virtual Socio Socio { get; set; } = null!;
}
