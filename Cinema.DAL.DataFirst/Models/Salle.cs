using System;
using System.Collections.Generic;

namespace Cinema.DAL.DataFirst.Models;

public partial class Salle
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public int Capacite { get; set; }

    public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
}
