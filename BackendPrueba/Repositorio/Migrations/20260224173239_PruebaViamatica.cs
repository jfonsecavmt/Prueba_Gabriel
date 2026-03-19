using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class PruebaViamatica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Peliculas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duracion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Peliculas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalaCines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaCines", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pelicula_SalaCines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPelicula = table.Column<int>(type: "int", nullable: true),
                    IdSala = table.Column<int>(type: "int", nullable: true),
                    FechaPublicacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdPeliculaNavigationId = table.Column<int>(type: "int", nullable: true),
                    IdSalaNavigationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pelicula_SalaCines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pelicula_SalaCines_Peliculas_IdPeliculaNavigationId",
                        column: x => x.IdPeliculaNavigationId,
                        principalTable: "Peliculas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Pelicula_SalaCines_SalaCines_IdSalaNavigationId",
                        column: x => x.IdSalaNavigationId,
                        principalTable: "SalaCines",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pelicula_SalaCines_IdPeliculaNavigationId",
                table: "Pelicula_SalaCines",
                column: "IdPeliculaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Pelicula_SalaCines_IdSalaNavigationId",
                table: "Pelicula_SalaCines",
                column: "IdSalaNavigationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pelicula_SalaCines");

            migrationBuilder.DropTable(
                name: "Peliculas");

            migrationBuilder.DropTable(
                name: "SalaCines");
        }
    }
}
