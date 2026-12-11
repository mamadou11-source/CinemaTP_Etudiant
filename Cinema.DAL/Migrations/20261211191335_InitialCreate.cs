using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cinema.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Films",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    DureeMinutes = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<double>(type: "float", nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Films", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Films_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Nom" },
                values: new object[,]
                {
                    { 1, "Action" },
                    { 2, "Comédie" },
                    { 3, "Science-fiction" },
                    { 4, "Drame" }
                });

            migrationBuilder.InsertData(
                table: "Films",
                columns: new[] { "Id", "Annee", "DureeMinutes", "GenreId", "Note", "Titre" },
                values: new object[,]
                {
                    { 1, 2010, 148, 3, 8.8000000000000007, "Inception" },
                    { 2, 2014, 169, 3, 8.6999999999999993, "Interstellar" },
                    { 3, 2008, 152, 1, 9.0, "The Dark Knight" },
                    { 4, 1988, 132, 1, 8.1999999999999993, "Die Hard" },
                    { 5, 1993, 107, 2, 7.0999999999999996, "Les Visiteurs" },
                    { 6, 2011, 112, 2, 8.4000000000000004, "Intouchables" },
                    { 7, 1994, 142, 4, 8.9000000000000004, "Forrest Gump" },
                    { 8, 1999, 189, 4, 8.5999999999999996, "La Ligne verte" },
                    { 9, 1999, 136, 3, 8.5, "Matrix" },
                    { 10, 2015, 120, 1, 8.0999999999999996, "Mad Max: Fury Road" },
                    { 11, 1998, 98, 2, 7.0, "Rush Hour" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Films_GenreId",
                table: "Films",
                column: "GenreId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Films");

            migrationBuilder.DropTable(
                name: "Genres");
        }
    }
}
