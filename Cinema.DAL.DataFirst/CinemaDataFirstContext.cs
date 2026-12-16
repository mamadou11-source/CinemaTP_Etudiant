using System;
using System.Collections.Generic;
using Cinema.DAL.DataFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DAL.DataFirst;

public partial class CinemaDataFirstContext : DbContext
{
    public CinemaDataFirstContext()
    {
    }

    public CinemaDataFirstContext(DbContextOptions<CinemaDataFirstContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Film> Films { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Salle> Salles { get; set; }

    public virtual DbSet<Seance> Seances { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CinemaDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Film>(entity =>
        {
            entity.HasIndex(e => e.GenreId, "IX_Films_GenreId");

            entity.Property(e => e.Titre).HasMaxLength(100);

            entity.HasOne(d => d.Genre).WithMany(p => p.Films).HasForeignKey(d => d.GenreId);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(e => e.Nom).HasMaxLength(50);
        });

        modelBuilder.Entity<Salle>(entity =>
        {
            entity.Property(e => e.Nom).HasMaxLength(50);
        });

        modelBuilder.Entity<Seance>(entity =>
        {
            entity.HasIndex(e => e.FilmId, "IX_Seances_FilmId");

            entity.HasIndex(e => e.SalleId, "IX_Seances_SalleId");

            entity.Property(e => e.Prix).HasColumnType("decimal(8, 2)");

            entity.HasOne(d => d.Film).WithMany(p => p.Seances)
                .HasForeignKey(d => d.FilmId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seances_Films");

            entity.HasOne(d => d.Salle).WithMany(p => p.Seances)
                .HasForeignKey(d => d.SalleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seances_Salles");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
