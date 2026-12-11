using Cinema.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DAL;

public class CinemaContext : DbContext
{
    // Chaîne de connexion (LocalDB). À adapter si vous utilisez SQL Server Express : Server=.\SQLEXPRESS
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=CinemaDb;Trusted_Connection=True;TrustServerCertificate=True";

    // Une propriété DbSet = une table
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Film> Films => Set<Film>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Contraintes de colonnes
        modelBuilder.Entity<Genre>().Property(g => g.Nom).IsRequired().HasMaxLength(50);
        modelBuilder.Entity<Film>().Property(f => f.Titre).IsRequired().HasMaxLength(100);

        // Données de départ (seed) : elles seront insérées par la migration
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Nom = "Action" },
            new Genre { Id = 2, Nom = "Comédie" },
            new Genre { Id = 3, Nom = "Science-fiction" },
            new Genre { Id = 4, Nom = "Drame" }
        );

        modelBuilder.Entity<Film>().HasData(
            new Film { Id = 1, Titre = "Inception", Annee = 2010, DureeMinutes = 148, Note = 8.8, GenreId = 3 },
            new Film { Id = 2, Titre = "Interstellar", Annee = 2014, DureeMinutes = 169, Note = 8.7, GenreId = 3 },
            new Film { Id = 3, Titre = "The Dark Knight", Annee = 2008, DureeMinutes = 152, Note = 9.0, GenreId = 1 },
            new Film { Id = 4, Titre = "Die Hard", Annee = 1988, DureeMinutes = 132, Note = 8.2, GenreId = 1 },
            new Film { Id = 5, Titre = "Les Visiteurs", Annee = 1993, DureeMinutes = 107, Note = 7.1, GenreId = 2 },
            new Film { Id = 6, Titre = "Intouchables", Annee = 2011, DureeMinutes = 112, Note = 8.4, GenreId = 2 },
            new Film { Id = 7, Titre = "Forrest Gump", Annee = 1994, DureeMinutes = 142, Note = 8.9, GenreId = 4 },
            new Film { Id = 8, Titre = "La Ligne verte", Annee = 1999, DureeMinutes = 189, Note = 8.6, GenreId = 4 },
            new Film { Id = 9, Titre = "Matrix", Annee = 1999, DureeMinutes = 136, Note = 8.5, GenreId = 3 },
            new Film { Id = 10, Titre = "Mad Max: Fury Road", Annee = 2015, DureeMinutes = 120, Note = 8.1, GenreId = 1 },
            new Film { Id = 11, Titre = "Rush Hour", Annee = 1998, DureeMinutes = 98, Note = 7.0, GenreId = 2 }
        );
    }
}
