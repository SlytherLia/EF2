using System;
using System.Collections.Generic;

namespace EF2.Models;

public partial class SchauspielerFilme
{
    public int Id { get; set; }

    public int SchauspielerId { get; set; }

    public int FilmId { get; set; }

    public virtual Filme Film { get; set; } = null!;

    public virtual Schauspieler Schauspieler { get; set; } = null!;
}
