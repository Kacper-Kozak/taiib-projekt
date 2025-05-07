using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class klasaPosrednia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ZamowienieZasob_Zamowienia_ZamowieniaZamowienieId",
                table: "ZamowienieZasob");

            migrationBuilder.DropForeignKey(
                name: "FK_ZamowienieZasob_Zasoby_ZasobyZasobId",
                table: "ZamowienieZasob");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ZamowienieZasob",
                table: "ZamowienieZasob");

            migrationBuilder.DropIndex(
                name: "IX_ZamowienieZasob_ZasobyZasobId",
                table: "ZamowienieZasob");

            migrationBuilder.RenameColumn(
                name: "ZasobyZasobId",
                table: "ZamowienieZasob",
                newName: "Ilosc");

            migrationBuilder.RenameColumn(
                name: "ZamowieniaZamowienieId",
                table: "ZamowienieZasob",
                newName: "ZasobId");

            migrationBuilder.AddColumn<int>(
                name: "ZamowienieId",
                table: "ZamowienieZasob",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ZamowienieZasob",
                table: "ZamowienieZasob",
                columns: new[] { "ZamowienieId", "ZasobId" });

            migrationBuilder.CreateIndex(
                name: "IX_ZamowienieZasob_ZasobId",
                table: "ZamowienieZasob",
                column: "ZasobId");

            migrationBuilder.AddForeignKey(
                name: "FK_ZamowienieZasob_Zamowienia_ZamowienieId",
                table: "ZamowienieZasob",
                column: "ZamowienieId",
                principalTable: "Zamowienia",
                principalColumn: "ZamowienieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ZamowienieZasob_Zasoby_ZasobId",
                table: "ZamowienieZasob",
                column: "ZasobId",
                principalTable: "Zasoby",
                principalColumn: "ZasobId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ZamowienieZasob_Zamowienia_ZamowienieId",
                table: "ZamowienieZasob");

            migrationBuilder.DropForeignKey(
                name: "FK_ZamowienieZasob_Zasoby_ZasobId",
                table: "ZamowienieZasob");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ZamowienieZasob",
                table: "ZamowienieZasob");

            migrationBuilder.DropIndex(
                name: "IX_ZamowienieZasob_ZasobId",
                table: "ZamowienieZasob");

            migrationBuilder.DropColumn(
                name: "ZamowienieId",
                table: "ZamowienieZasob");

            migrationBuilder.RenameColumn(
                name: "Ilosc",
                table: "ZamowienieZasob",
                newName: "ZasobyZasobId");

            migrationBuilder.RenameColumn(
                name: "ZasobId",
                table: "ZamowienieZasob",
                newName: "ZamowieniaZamowienieId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ZamowienieZasob",
                table: "ZamowienieZasob",
                columns: new[] { "ZamowieniaZamowienieId", "ZasobyZasobId" });

            migrationBuilder.CreateIndex(
                name: "IX_ZamowienieZasob_ZasobyZasobId",
                table: "ZamowienieZasob",
                column: "ZasobyZasobId");

            migrationBuilder.AddForeignKey(
                name: "FK_ZamowienieZasob_Zamowienia_ZamowieniaZamowienieId",
                table: "ZamowienieZasob",
                column: "ZamowieniaZamowienieId",
                principalTable: "Zamowienia",
                principalColumn: "ZamowienieId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ZamowienieZasob_Zasoby_ZasobyZasobId",
                table: "ZamowienieZasob",
                column: "ZasobyZasobId",
                principalTable: "Zasoby",
                principalColumn: "ZasobId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
