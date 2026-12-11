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
        throw new NotImplementedException("Exercice 1 : GetAll");
    }

    // =====================================================================
    //  EXERCICE 2 : retourner le film dont l'Id est donné (ou null s'il n'existe pas)
    //  Indices : Include(f => f.Genre), FirstOrDefault(f => f.Id == id)
    // =====================================================================
    public FilmDto? GetById(int id)
    {
        // TODO 2
        throw new NotImplementedException("Exercice 2 : GetById");
    }

    // =====================================================================
    //  EXERCICE 3 : retourner les films dont le titre CONTIENT le mot saisi
    //  Indices : Where(f => f.Titre.Contains(mot)), Include, OrderBy, ToList
    // =====================================================================
    public List<FilmDto> RechercherParTitre(string mot)
    {
        // TODO 3
        throw new NotImplementedException("Exercice 3 : RechercherParTitre");
    }

    // =====================================================================
    //  EXERCICE 4 : retourner les films d'un genre (GenreId), triés par titre
    //  Indices : Where(f => f.GenreId == genreId)
    // =====================================================================
    public List<FilmDto> GetParGenre(int genreId)
    {
        // TODO 4
        throw new NotImplementedException("Exercice 4 : GetParGenre");
    }

    // =====================================================================
    //  EXERCICE 5 : retourner les n films les mieux notés (meilleure note d'abord)
    //  Indices : OrderByDescending(f => f.Note), Take(n)
    // =====================================================================
    public List<FilmDto> GetMeilleursFilms(int n)
    {
        // TODO 5
        throw new NotImplementedException("Exercice 5 : GetMeilleursFilms");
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
        throw new NotImplementedException("Exercice 6a : NombreFilms");
    }

    public double DureeMoyenne()
    {
        // TODO 6b
        throw new NotImplementedException("Exercice 6b : DureeMoyenne");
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
        throw new NotImplementedException("Exercice 7 : Ajouter");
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
        throw new NotImplementedException("Exercice 8 : ModifierNote");
    }

    // =====================================================================
    //  EXERCICE 9 : supprimer un film
    //  Étapes : 1) retrouver le film  2) s'il n'existe pas -> return false
    //           3) _context.Films.Remove(film); SaveChanges(); return true
    // =====================================================================
    public bool Supprimer(int id)
    {
        // TODO 9
        throw new NotImplementedException("Exercice 9 : Supprimer");
    }

    // =====================================================================
    //  BONUS : nombre de films par genre
    //  Indice : _context.Genres.Select(g => new GenreStatDto { GenreNom = g.Nom, NombreFilms = g.Films.Count() })
    // =====================================================================
    public List<GenreStatDto> NombreFilmsParGenre()
    {
        // TODO BONUS
        throw new NotImplementedException("Bonus : NombreFilmsParGenre");
    }
}
