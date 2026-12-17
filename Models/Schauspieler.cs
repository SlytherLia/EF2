using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EF2.Models;

public partial class Schauspieler
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string? Vorname { get; set; }

    [Required]
    [StringLength(50)]
    public string? Nachname { get; set; }

    public virtual ICollection<SchauspielerFilme> SchauspielerFilmes { get; set; } = new List<SchauspielerFilme>();
}
