using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF2.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           /* 
             migrationBuilder.CreateTable(
                name: "Filme",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FilmName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Erscheinungsjahr = table.Column<short>(type: "smallint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Filme__3214EC075EF83A3D", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schauspieler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vorname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Nachname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Schauspi__3214EC071F0BECC1", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schauspieler_Filme",
                columns: table => new
                {
                    schauspieler_id = table.Column<int>(type: "int", nullable: false),
                    film_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK__Schauspie__film___403A8C7D",
                        column: x => x.film_id,
                        principalTable: "Filme",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK__Schauspie__schau__3F466844",
                        column: x => x.schauspieler_id,
                        principalTable: "Schauspieler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Schauspieler_Filme_film_id",
                table: "Schauspieler_Filme",
                column: "film_id");

            migrationBuilder.CreateIndex(
                name: "IX_Schauspieler_Filme_schauspieler_id",
                table: "Schauspieler_Filme",
                column: "schauspieler_id");
           */
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            /*
            migrationBuilder.DropTable(
                name: "Schauspieler_Filme");

            migrationBuilder.DropTable(
                name: "Filme");

            migrationBuilder.DropTable(
                name: "Schauspieler");
            */
        }
    }
}
