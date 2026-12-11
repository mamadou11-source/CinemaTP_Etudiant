using Cinema.BLL.DTOs;
using Cinema.DAL;

namespace Cinema.BLL.Services;

public class GenreService
{
    private readonly CinemaContext _context;

    public GenreService(CinemaContext context)
    {
        _context = context;
    }

    // Déjà fourni : retourne tous les genres (en DTO)
    public List<GenreDto> GetAll()
    {
        return _context.Genres
            .OrderBy(g => g.Nom)
            .Select(g => new GenreDto { Id = g.Id, Nom = g.Nom })
            .ToList();
    }
}
