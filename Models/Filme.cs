using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EF2.Models;

public partial class Filme
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string? FilmName { get; set; }
    
    [Required]
    public short? Erscheinungsjahr { get; set; }

    [StringLength(50)]
    public string? Genre { get; set; }

    public virtual ICollection<SchauspielerFilme> SchauspielerFilmes { get; set; } = new List<SchauspielerFilme>();
}
