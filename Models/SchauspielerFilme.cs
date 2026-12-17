using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EF2.Models;

public partial class SchauspielerFilme
{
    public int Id { get; set; }

    [Required]
    public int SchauspielerId { get; set; }

    [Required]
    public int FilmId { get; set; }

    public virtual Filme Film { get; set; } = null!;

    public virtual Schauspieler Schauspieler { get; set; } = null!;
}
