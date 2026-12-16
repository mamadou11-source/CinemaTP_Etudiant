using Cinema.BLL.DTOs;
using Cinema.DAL.DataFirst;
using Cinema.DAL.DataFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.BLL.Services;

public class SeanceService
{
    private readonly CinemaDataFirstContext _context;

    public SeanceService(CinemaDataFirstContext context)
    {
        _context = context;
    }

    private static SeanceDto ConvertirEnDto(Seance seance)
    {
        return new SeanceDto
        {
            Id = seance.Id,
            FilmId = seance.FilmId,
            FilmTitre = seance.Film.Titre,
            SalleId = seance.SalleId,
            SalleNom = seance.Salle.Nom,
            DateHeure = seance.DateHeure,
            Prix = seance.Prix
        };
    }

    public List<SeanceDto> GetAll()
    {
        return _context.Seances
            .Include(s => s.Film)
            .Include(s => s.Salle)
            .OrderBy(s => s.DateHeure)
            .Select(s => ConvertirEnDto(s))
            .ToList();
    }

    public List<SeanceDto> GetParFilm(int filmId)
    {
        return _context.Seances
            .Include(s => s.Film)
            .Include(s => s.Salle)
            .Where(s => s.FilmId == filmId)
            .OrderBy(s => s.DateHeure)
            .Select(s => ConvertirEnDto(s))
            .ToList();
    }

    public List<SeanceDto> GetParDate(DateTime date)
    {
        return _context.Seances
            .Include(s => s.Film)
            .Include(s => s.Salle)
            .Where(s => s.DateHeure.Date == date.Date)
            .OrderBy(s => s.DateHeure)
            .Select(s => ConvertirEnDto(s))
            .ToList();
    }

    public void Ajouter(SeanceDto dto)
    {
        var seance = new Seance
        {
            FilmId = dto.FilmId,
            SalleId = dto.SalleId,
            DateHeure = dto.DateHeure,
            Prix = dto.Prix
        };

        _context.Seances.Add(seance);

        try
        {
            _context.SaveChanges();
        }
        catch
        {
            _context.Entry(seance).State = EntityState.Detached;
            throw;
        }
    }

    public bool Annuler(int id)
    {
        var seance = _context.Seances.FirstOrDefault(s => s.Id == id);

        if (seance == null)
            return false;

        _context.Seances.Remove(seance);
        _context.SaveChanges();

        return true;
    }

    public List<SalleStatDto> NombreSeancesParSalle()
    {
        return _context.Salles
            .Select(s => new SalleStatDto
            {
                SalleNom = s.Nom,
                NombreSeances = s.Seances.Count()
            })
            .ToList();
    }

}