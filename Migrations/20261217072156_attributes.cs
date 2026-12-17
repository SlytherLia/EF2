using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF2.Migrations
{
    /// <inheritdoc />
    public partial class attributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK__Schauspie__film___403A8C7D",
            //    table: "Schauspieler_Filme");

            //migrationBuilder.DropForeignKey(
            //    name: "FK__Schauspie__schau__3F466844",
            //    table: "Schauspieler_Filme");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK__Schauspi__3214EC071F0BECC1",
            //    table: "Schauspieler");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK__Filme__3214EC075EF83A3D",
            //    table: "Filme");

            //migrationBuilder.AddColumn<int>(
            //    name: "Id",
            //    table: "Schauspieler_Filme",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0)
            //    .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Vorname",
                table: "Schauspieler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Nachname",
                table: "Schauspieler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FilmName",
                table: "Filme",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "Erscheinungsjahr",
                table: "Filme",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK__Schauspi__3214EC072CE34D28",
            //    table: "Schauspieler_Filme",
            //    column: "Id");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK__Schauspi__3214EC0779EDDE82",
            //    table: "Schauspieler",
            //    column: "Id");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK__Filme__3214EC07412EEB57",
            //    table: "Filme",
            //    column: "Id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK__Schauspie__film___49C3F6B7",
            //    table: "Schauspieler_Filme",
            //    column: "film_id",
            //    principalTable: "Filme",
            //    principalColumn: "Id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK__Schauspie__schau__48CFD27E",
            //    table: "Schauspieler_Filme",
            //    column: "schauspieler_id",
            //    principalTable: "Schauspieler",
            //    principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK__Schauspie__film___49C3F6B7",
            //    table: "Schauspieler_Filme");

            //migrationBuilder.DropForeignKey(
            //    name: "FK__Schauspie__schau__48CFD27E",
            //    table: "Schauspieler_Filme");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK__Schauspi__3214EC072CE34D28",
            //    table: "Schauspieler_Filme");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK__Schauspi__3214EC0779EDDE82",
            //    table: "Schauspieler");

            //migrationBuilder.DropPrimaryKey(
            //    name: "PK__Filme__3214EC07412EEB57",
            //    table: "Filme");

            //migrationBuilder.DropColumn(
            //    name: "Id",
            //    table: "Schauspieler_Filme");

            migrationBuilder.AlterColumn<string>(
                name: "Vorname",
                table: "Schauspieler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Nachname",
                table: "Schauspieler",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "FilmName",
                table: "Filme",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<short>(
                name: "Erscheinungsjahr",
                table: "Filme",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK__Schauspi__3214EC071F0BECC1",
            //    table: "Schauspieler",
            //    column: "Id");

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK__Filme__3214EC075EF83A3D",
            //    table: "Filme",
            //    column: "Id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK__Schauspie__film___403A8C7D",
            //    table: "Schauspieler_Filme",
            //    column: "film_id",
            //    principalTable: "Filme",
            //    principalColumn: "Id");

            //migrationBuilder.AddForeignKey(
            //    name: "FK__Schauspie__schau__3F466844",
            //    table: "Schauspieler_Filme",
            //    column: "schauspieler_id",
            //    principalTable: "Schauspieler",
            //    principalColumn: "Id");
        }
    }
}
