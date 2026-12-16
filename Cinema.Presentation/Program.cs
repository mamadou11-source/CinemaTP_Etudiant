using System.Globalization;
using Cinema.BLL.DTOs;
using Cinema.BLL.Services;
using Cinema.DAL;
using Cinema.DAL.DataFirst;

namespace Cinema.Presentation;

internal class Program
{
    private static FilmService _filmService = null!;
    private static GenreService _genreService = null!;
    private static SeanceService _seanceService = null!;

    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // on utilise le point pour les décimales

        using var context = new CinemaContext();
        _filmService = new FilmService(context);
        _genreService = new GenreService(context);

        using var contextDataFirst = new CinemaDataFirstContext();
        _seanceService = new SeanceService(contextDataFirst);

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
                    case "11": AfficherSeances(_seanceService.GetAll()); break;
                    case "12": SeancesParFilm(); break;
                    case "13": SeancesParDate(); break;
                    case "14": AjouterUneSeance(); break;
                    case "15": AnnulerUneSeance(); break;
                    case "16": AfficherNombreSeancesParSalle(); break;
                    case "0": continuer = false; break;
                    default: Console.WriteLine("Choix invalide."); break;
                }
            }
            catch (NotImplementedException ex)
            {
                // Affiché tant que l'exercice n'est pas fait
                Console.WriteLine($"[À FAIRE] {ex.Message}");
            }
            catch (Exception ex)
            {
                // Par exemple : un FilmId ou un SalleId qui n'existe pas
                Console.WriteLine($"[ERREUR] {ex.GetBaseException().Message}");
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
        Console.WriteLine("11 - Afficher toutes les séances");
        Console.WriteLine("12 - Séances d'un film");
        Console.WriteLine("13 - Séances d'une date");
        Console.WriteLine("14 - Ajouter une séance");
        Console.WriteLine("15 - Annuler une séance");
        Console.WriteLine("16 - Nombre de séances par salle");
        Console.WriteLine("0  - Quitter");
        Console.Write("Votre choix : ");
    }

    // ------------------------- ACTIONS PARTIE 1 -------------------------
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

    // ------------------------- PARTIE 2 : SÉANCES -------------------------
    private static void AfficherSeances(List<SeanceDto> seances)
    {
        if (seances.Count == 0)
        {
            Console.WriteLine("Aucune séance trouvée.");
            return;
        }

        Console.WriteLine($"{"Id",3} | {"Film",-22} | {"Salle",-9} | {"Date et heure",-16} | {"Prix",6}");
        Console.WriteLine(new string('-', 70));

        foreach (SeanceDto s in seances)
        {
            Console.WriteLine($"{s.Id,3} | {s.FilmTitre,-22} | {s.SalleNom,-9} | {s.DateHeure:yyyy-MM-dd HH:mm} | {s.Prix,6:0.00}");
        }
    }

    private static void SeancesParFilm()
    {
        foreach (FilmDto f in _filmService.GetAll())
        {
            Console.WriteLine($" {f.Id} - {f.Titre}");
        }

        int filmId = LireEntier("Id du film : ");
        AfficherSeances(_seanceService.GetParFilm(filmId));
    }

    private static void SeancesParDate()
    {
        Console.Write("Date (AAAA-MM-JJ) : ");

        if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
        {
            AfficherSeances(_seanceService.GetParDate(date));
        }
        else
        {
            Console.WriteLine("Date invalide.");
        }
    }

    private static void AjouterUneSeance()
    {
        int filmId = LireEntier("Id du film (1 à 11) : ");
        int salleId = LireEntier("Id de la salle (1 = Salle 1, 2 = Salle 2, 3 = Salle VIP) : ");

        Console.Write("Date et heure (AAAA-MM-JJ HH:mm) : ");

        if (!DateTime.TryParse(Console.ReadLine(), out DateTime dateHeure))
        {
            Console.WriteLine("Date invalide.");
            return;
        }

        decimal prix = (decimal)LireDecimal("Prix : ");

        var dto = new SeanceDto
        {
            FilmId = filmId,
            SalleId = salleId,
            DateHeure = dateHeure,
            Prix = prix
        };

        _seanceService.Ajouter(dto);
        Console.WriteLine("Séance ajoutée.");
    }

    private static void AnnulerUneSeance()
    {
        int id = LireEntier("Id de la séance à annuler : ");
        bool ok = _seanceService.Annuler(id);

        Console.WriteLine(ok ? "Séance annulée." : "Séance introuvable.");
    }

    // ------------------------- BONUS : NOMBRE DE SÉANCES PAR SALLE -------------------------
    private static void AfficherNombreSeancesParSalle()
    {
        foreach (SalleStatDto stat in _seanceService.NombreSeancesParSalle())
        {
            Console.WriteLine($"{stat.SalleNom,-18} : {stat.NombreSeances} séance(s)");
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