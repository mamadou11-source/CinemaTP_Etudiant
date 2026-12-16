using System;
using System.Collections.Generic;

namespace Cinema.DAL.DataFirst.Models;

public partial class Seance
{
    public int Id { get; set; }

    public int FilmId { get; set; }

    public int SalleId { get; set; }

    public DateTime DateHeure { get; set; }

    public decimal Prix { get; set; }

    public virtual Film Film { get; set; } = null!;

    public virtual Salle Salle { get; set; } = null!;
}
