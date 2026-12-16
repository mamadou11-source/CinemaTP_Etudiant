namespace Cinema.BLL.DTOs;

public class SeanceDto
{
    public int Id { get; set; }
    public int FilmId { get; set; }
    public string FilmTitre { get; set; } = string.Empty;
    public int SalleId { get; set; }
    public string SalleNom { get; set; } = string.Empty;
    public DateTime DateHeure { get; set; }
    public decimal Prix { get; set; }
}