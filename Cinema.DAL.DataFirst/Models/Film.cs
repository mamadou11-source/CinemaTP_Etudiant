using System;
using System.Collections.Generic;

namespace Cinema.DAL.DataFirst.Models;

public partial class Film
{
    public int Id { get; set; }

    public string Titre { get; set; } = null!;

    public int Annee { get; set; }

    public int DureeMinutes { get; set; }

    public double Note { get; set; }

    public int GenreId { get; set; }

    public virtual Genre Genre { get; set; } = null!;

    public virtual ICollection<Seance> Seances { get; set; } = new List<Seance>();
}
