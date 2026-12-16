using System;
using System.Collections.Generic;

namespace Cinema.DAL.DataFirst.Models;

public partial class Genre
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public virtual ICollection<Film> Films { get; set; } = new List<Film>();
}
