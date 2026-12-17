using System;
using System.Collections.Generic;

namespace EF2.Models;

public partial class Schauspieler
{
    public int Id { get; set; }

    public string? Vorname { get; set; }

    public string? Nachname { get; set; }

    public virtual ICollection<SchauspielerFilme> SchauspielerFilmes { get; set; } = new List<SchauspielerFilme>();
}
