using System.Globalization;
using Cinema.BLL.DTOs;
using Cinema.BLL.Services;
using Cinema.DAL;

namespace Cinema.Presentation;

internal class Program
{
    private static FilmService _filmService = null!;
    private static GenreService _genreService = null!;

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // on utilise le point pour les décimales

        using var context = new CinemaContext();
        _filmService = new FilmService(context);
        _genreService = new GenreService(context);

        bool continuer = true;
        while (continuer)
        {
            AfficherMenu();
            string choix = Console.ReadLine() ?? "";
            Console.WriteLine();

            try
            {
                switch (choix)
                {
                    case "1": AfficherTousLesFilms(); break;
                    case "2": ChercherParId(); break;
                    case "3": ChercherParTitre(); break;
                    case "4": ChercherParGenre(); break;
                    case "5": AfficherMeilleursFilms(); break;
                    case "6": AfficherStatistiques(); break;
                    case "7": AjouterUnFilm(); break;
                    case "8": ModifierLaNote(); break;
                    case "9": SupprimerUnFilm(); break;
                    case "10": AfficherNombreParGenre(); break;
                    case "0": continuer = false; break;
                    default: Console.WriteLine("Choix invalide."); break;
                }
            }
            catch (NotImplementedException ex)
            {
                // Affiché tant que l'exercice n'est pas fait
                Console.WriteLine($"[À FAIRE] {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    // ------------------------- MENU -------------------------
    private static void AfficherMenu()
    {
        Console.WriteLine("========== CINÉMA ==========");
        Console.WriteLine("1  - Afficher tous les films");
        Console.WriteLine("2  - Chercher un film par Id");
        Console.WriteLine("3  - Rechercher par titre");
        Console.WriteLine("4  - Films d'un genre");
        Console.WriteLine("5  - Les meilleurs films");
        Console.WriteLine("6  - Statistiques");
        Console.WriteLine("7  - Ajouter un film");
        Console.WriteLine("8  - Modifier la note d'un film");
        Console.WriteLine("9  - Supprimer un film");
        Console.WriteLine("10 - (Bonus) Nombre de films par genre");
        Console.WriteLine("0  - Quitter");
        Console.Write("Votre choix : ");
    }

    // ------------------------- ACTIONS -------------------------
    private static void AfficherTousLesFilms()
    {
        AfficherFilms(_filmService.GetAll());
    }

    private static void ChercherParId()
    {
        int id = LireEntier("Id du film : ");
        FilmDto? film = _filmService.GetById(id);

        if (film == null)
        {
            Console.WriteLine("Film introuvable.");
        }
        else
        {
            AfficherFilms(new List<FilmDto> { film });
        }
    }

    private static void ChercherParTitre()
    {
        Console.Write("Mot à chercher dans le titre : ");
        string mot = Console.ReadLine() ?? "";
        AfficherFilms(_filmService.RechercherParTitre(mot));
    }

    private static void ChercherParGenre()
    {
        AfficherGenres();
        int genreId = LireEntier("Id du genre : ");
        AfficherFilms(_filmService.GetParGenre(genreId));
    }

    private static void AfficherMeilleursFilms()
    {
        int n = LireEntier("Combien de films ? ");
        AfficherFilms(_filmService.GetMeilleursFilms(n));
    }

    private static void AfficherStatistiques()
    {
        Console.WriteLine($"Nombre de films : {_filmService.NombreFilms()}");
        Console.WriteLine($"Durée moyenne   : {_filmService.DureeMoyenne():0.0} minutes");
    }

    private static void AjouterUnFilm()
    {
        Console.Write("Titre : ");
        string titre = Console.ReadLine() ?? "";
        int annee = LireEntier("Année : ");
        int duree = LireEntier("Durée (minutes) : ");
        double note = LireDecimal("Note (0 à 10) : ");
        AfficherGenres();
        int genreId = LireEntier("Id du genre : ");

        var dto = new FilmDto
        {
            Titre = titre,
            Annee = annee,
            DureeMinutes = duree,
            Note = note,
            GenreId = genreId
        };

        _filmService.Ajouter(dto);
        Console.WriteLine("Film ajouté.");
    }

    private static void ModifierLaNote()
    {
        int id = LireEntier("Id du film : ");
        double note = LireDecimal("Nouvelle note : ");

        bool ok = _filmService.ModifierNote(id, note);
        Console.WriteLine(ok ? "Note modifiée." : "Film introuvable.");
    }

    private static void SupprimerUnFilm()
    {
        int id = LireEntier("Id du film à supprimer : ");

        bool ok = _filmService.Supprimer(id);
        Console.WriteLine(ok ? "Film supprimé." : "Film introuvable.");
    }

    private static void AfficherNombreParGenre()
    {
        foreach (GenreStatDto stat in _filmService.NombreFilmsParGenre())
        {
            Console.WriteLine($"{stat.GenreNom,-18} : {stat.NombreFilms} film(s)");
        }
    }

    // ------------------------- OUTILS D'AFFICHAGE / SAISIE -------------------------
    private static void AfficherGenres()
    {
        Console.WriteLine("Genres disponibles :");
        foreach (GenreDto g in _genreService.GetAll())
        {
            Console.WriteLine($"  {g.Id} - {g.Nom}");
        }
    }

    private static void AfficherFilms(List<FilmDto> films)
    {
        if (films.Count == 0)
        {
            Console.WriteLine("Aucun film trouvé.");
            return;
        }

        Console.WriteLine($"{"Id",3} | {"Titre",-22} | {"Année",5} | {"Durée",7} | {"Note",4} | Genre");
        Console.WriteLine(new string('-', 75));
        foreach (FilmDto f in films)
        {
            Console.WriteLine($"{f.Id,3} | {f.Titre,-22} | {f.Annee,5} | {f.DureeMinutes,3} min | {f.Note,4:0.0} | {f.GenreNom}");
        }
    }

    private static int LireEntier(string message)
    {
        int valeur;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out valeur))
        {
            Console.Write("Nombre invalide, recommencez : ");
        }
        return valeur;
    }

    private static double LireDecimal(string message)
    {
        double valeur;
        Console.Write(message);
        while (!double.TryParse((Console.ReadLine() ?? "").Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out valeur))
        {
            Console.Write("Nombre invalide, recommencez : ");
        }
        return valeur;
    }
}
