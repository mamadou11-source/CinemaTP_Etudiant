namespace Cinema.BLL.DTOs;

// DTO = Data Transfer Object : un "colis" de données simple envoyé à la couche Présentation.
// La Présentation ne voit JAMAIS l'entité Film, seulement ce DTO.
public class FilmDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public int Annee { get; set; }
    public int DureeMinutes { get; set; }
    public double Note { get; set; }
    public int GenreId { get; set; }
    public string GenreNom { get; set; } = string.Empty;   // aplati : on affiche le nom, pas l'objet Genre
}
