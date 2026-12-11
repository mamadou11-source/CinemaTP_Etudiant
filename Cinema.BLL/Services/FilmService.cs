using Cinema.BLL.DTOs;
using Cinema.DAL;
using Cinema.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.BLL.Services;

public class FilmService
{
    private readonly CinemaContext _context;

    public FilmService(CinemaContext context)
    {
        _context = context;
    }

    // =====================================================================
    //  OUTIL DÉJÀ FOURNI : convertit une entité Film en FilmDto
    //  (pour que la Présentation ne manipule jamais l'entité)
    //  Attention : le Genre doit être chargé avec .Include(f => f.Genre)
    // =====================================================================
    private static FilmDto ConvertirEnDto(Film film)
    {
        return new FilmDto
        {
            Id = film.Id,
            Titre = film.Titre,
            Annee = film.Annee,
            DureeMinutes = film.DureeMinutes,
            Note = film.Note,
            GenreId = film.GenreId,
            GenreNom = film.Genre?.Nom ?? string.Empty
        };
    }

    // =====================================================================
    //  EXERCICE 1 : retourner tous les films, triés par titre (A -> Z)
    //  Indices : Include(f => f.Genre), OrderBy, ToList, puis ConvertirEnDto
    // =====================================================================
    public List<FilmDto> GetAll()
    {
        // TODO 1
      var films = _context.Films
            .Include(f => f.Genre)
            .OrderBy(f => f.Titre)
            .ToList();
        return films.Select(f => ConvertirEnDto(f)).ToList();
    }

    // =====================================================================
    //  EXERCICE 2 : retourner le film dont l'Id est donné (ou null s'il n'existe pas)
    //  Indices : Include(f => f.Genre), FirstOrDefault(f => f.Id == id)
    // =====================================================================
    public FilmDto? GetById(int id)
    {
        // TODO 2
        var film = _context.Films
            .Include(f => f.Genre)
            .FirstOrDefault(f => f.Id == id);
        if (film == null)
            return null;

            return ConvertirEnDto(film);
    }

    // =====================================================================
    //  EXERCICE 3 : retourner les films dont le titre CONTIENT le mot saisi
    //  Indices : Where(f => f.Titre.Contains(mot)), Include, OrderBy, ToList
    // =====================================================================
    public List<FilmDto> RechercherParTitre(string mot)
    {
        // TODO 3
        var films = _context.Films
        .Include(f => f.Genre)
        .Where(f => f.Titre.Contains(mot))
        .OrderBy(f => f.Titre)
        .ToList();

        return films.Select(f => ConvertirEnDto(f)).ToList();
    }

    // =====================================================================
    //  EXERCICE 4 : retourner les films d'un genre (GenreId), triés par titre
    //  Indices : Where(f => f.GenreId == genreId)
    // =====================================================================
    public List<FilmDto> GetParGenre(int genreId)
    {
        // TODO 4
        var films = _context.Films
        .Include(f => f.Genre)
        .Where(f => f.GenreId == genreId)
        .OrderBy(f => f.Titre)
        .ToList();

        return films.Select(f => ConvertirEnDto(f)).ToList();

    }

    // =====================================================================
    //  EXERCICE 5 : retourner les n films les mieux notés (meilleure note d'abord)
    //  Indices : OrderByDescending(f => f.Note), Take(n)
    // =====================================================================
    public List<FilmDto> GetMeilleursFilms(int n)
    {
        // TODO 5
        var films = _context.Films
        .Include(f => f.Genre)
        .OrderByDescending(f => f.Note)
        .Take(n)
        .ToList();

        return films.Select(f => ConvertirEnDto(f)).ToList();
    }

    // =====================================================================
    //  EXERCICE 6 : statistiques
    //  6a : le nombre total de films          -> Count()
    //  6b : la durée moyenne en minutes       -> Average(f => f.DureeMinutes)
    //       (si la table est vide, retourner 0 -> utiliser Any())
    // =====================================================================
    public int NombreFilms()
    {
        // TODO 6a
        return _context.Films.Count();
    }

    public double DureeMoyenne()
    {
        // TODO 6b
        if (!_context.Films.Any())
            return 0;

        return _context.Films.Average(f => f.DureeMinutes);
    }

    // =====================================================================
    //  EXERCICE 7 : ajouter un film
    //  Étapes : 1) créer un objet Film à partir du FilmDto (new Film { ... })
    //           2) _context.Films.Add(film)
    //           3) _context.SaveChanges()
    //  Attention : ne pas copier l'Id (la base le génère toute seule)
    // =====================================================================
    public void Ajouter(FilmDto dto)
    {
        // TODO 7
        var film = new Film
        {
            Titre = dto.Titre,
            Annee = dto.Annee,
            DureeMinutes = dto.DureeMinutes,
            Note = dto.Note,
            GenreId = dto.GenreId
        };

        _context.Films.Add(film);
        _context.SaveChanges();
    }

    // =====================================================================
    //  EXERCICE 8 : modifier la note d'un film
    //  Étapes : 1) retrouver le film (FirstOrDefault ou Find)
    //           2) s'il n'existe pas -> return false
    //           3) film.Note = nouvelleNote; SaveChanges(); return true
    // =====================================================================
    public bool ModifierNote(int id, double nouvelleNote)
    {
        // TODO 8
        var film = _context.Films.FirstOrDefault(f => f.Id == id);
        if (film == null)
            return false;

        film.Note = nouvelleNote;
        _context.SaveChanges();
        return true;
    }

    // =====================================================================
    //  EXERCICE 9 : supprimer un film
    //  Étapes : 1) retrouver le film  2) s'il n'existe pas -> return false
    //           3) _context.Films.Remove(film); SaveChanges(); return true
    // =====================================================================
    public bool Supprimer(int id)
    {
        // TODO 9
        var film = _context.Films.FirstOrDefault(f => f.Id == id);
        if (film == null)
            return false;

        _context.Films.Remove(film);
        _context.SaveChanges();
        return true;
    }

    // =====================================================================
    //  BONUS : nombre de films par genre
    //  Indice : _context.Genres.Select(g => new GenreStatDto { GenreNom = g.Nom, NombreFilms = g.Films.Count() })
    // =====================================================================
    public List<GenreStatDto> NombreFilmsParGenre()
    {
        // TODO BONUS
        return _context.Genres
               .Select(g => new GenreStatDto
               {
                   GenreNom = g.Nom,
                   NombreFilms = g.Films.Count()
               })
               .ToList();
    }
}
