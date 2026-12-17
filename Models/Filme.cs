using System;
using System.Collections.Generic;

namespace EF2.Models;

public partial class Filme
{
    public int Id { get; set; }

    public string? FilmName { get; set; }

    public short? Erscheinungsjahr { get; set; }

    public virtual ICollection<SchauspielerFilme> SchauspielerFilmes { get; set; } = new List<SchauspielerFilme>();
}
