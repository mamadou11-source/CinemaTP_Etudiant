namespace Cinema.DAL.Models;

public class Film
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public int Annee { get; set; }
    public int DureeMinutes { get; set; }
    public double Note { get; set; }

    // Clé étrangère + propriété de navigation : un film appartient à un genre
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}
