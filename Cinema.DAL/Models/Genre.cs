namespace Cinema.DAL.Models;

public class Genre
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;

    // Un genre possède plusieurs films
    public List<Film> Films { get; set; } = new();
}
