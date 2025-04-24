using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Uzytkownicy",
                columns: table => new
                {
                    UzytkownikId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Rola = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uzytkownicy", x => x.UzytkownikId);
                });

            migrationBuilder.CreateTable(
                name: "Zasoby",
                columns: table => new
                {
                    ZasobId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ilosc = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zasoby", x => x.ZasobId);
                });

            migrationBuilder.CreateTable(
                name: "Zamowienia",
                columns: table => new
                {
                    ZamowienieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UzytkownikId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zamowienia", x => x.ZamowienieId);
                    table.ForeignKey(
                        name: "FK_Zamowienia_Uzytkownicy_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "Uzytkownicy",
                        principalColumn: "UzytkownikId");
                });

            migrationBuilder.CreateTable(
                name: "Zlecenia",
                columns: table => new
                {
                    ZlecenieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Opis = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZleceniodawcaId = table.Column<int>(type: "int", nullable: false),
                    WykonawcaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zlecenia", x => x.ZlecenieId);
                    table.ForeignKey(
                        name: "FK_Zlecenia_Uzytkownicy_WykonawcaId",
                        column: x => x.WykonawcaId,
                        principalTable: "Uzytkownicy",
                        principalColumn: "UzytkownikId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Zlecenia_Uzytkownicy_ZleceniodawcaId",
                        column: x => x.ZleceniodawcaId,
                        principalTable: "Uzytkownicy",
                        principalColumn: "UzytkownikId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ZamowienieZasob",
                columns: table => new
                {
                    ZamowieniaZamowienieId = table.Column<int>(type: "int", nullable: false),
                    ZasobyZasobId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZamowienieZasob", x => new { x.ZamowieniaZamowienieId, x.ZasobyZasobId });
                    table.ForeignKey(
                        name: "FK_ZamowienieZasob_Zamowienia_ZamowieniaZamowienieId",
                        column: x => x.ZamowieniaZamowienieId,
                        principalTable: "Zamowienia",
                        principalColumn: "ZamowienieId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZamowienieZasob_Zasoby_ZasobyZasobId",
                        column: x => x.ZasobyZasobId,
                        principalTable: "Zasoby",
                        principalColumn: "ZasobId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sprzety",
                columns: table => new
                {
                    SprzetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Typ = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ZlecenieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sprzety", x => x.SprzetId);
                    table.ForeignKey(
                        name: "FK_Sprzety_Zlecenia_ZlecenieId",
                        column: x => x.ZlecenieId,
                        principalTable: "Zlecenia",
                        principalColumn: "ZlecenieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wiadomosci",
                columns: table => new
                {
                    WiadomoscId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tresc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataWyslania = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NadawcaId = table.Column<int>(type: "int", nullable: false),
                    AdresatId = table.Column<int>(type: "int", nullable: false),
                    ZlecenieId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wiadomosci", x => x.WiadomoscId);
                    table.ForeignKey(
                        name: "FK_Wiadomosci_Uzytkownicy_AdresatId",
                        column: x => x.AdresatId,
                        principalTable: "Uzytkownicy",
                        principalColumn: "UzytkownikId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Wiadomosci_Uzytkownicy_NadawcaId",
                        column: x => x.NadawcaId,
                        principalTable: "Uzytkownicy",
                        principalColumn: "UzytkownikId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Wiadomosci_Zlecenia_ZlecenieId",
                        column: x => x.ZlecenieId,
                        principalTable: "Zlecenia",
                        principalColumn: "ZlecenieId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sprzety_ZlecenieId",
                table: "Sprzety",
                column: "ZlecenieId");

            migrationBuilder.CreateIndex(
                name: "IX_Wiadomosci_AdresatId",
                table: "Wiadomosci",
                column: "AdresatId");

            migrationBuilder.CreateIndex(
                name: "IX_Wiadomosci_NadawcaId",
                table: "Wiadomosci",
                column: "NadawcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Wiadomosci_ZlecenieId",
                table: "Wiadomosci",
                column: "ZlecenieId");

            migrationBuilder.CreateIndex(
                name: "IX_Zamowienia_UzytkownikId",
                table: "Zamowienia",
                column: "UzytkownikId");

            migrationBuilder.CreateIndex(
                name: "IX_ZamowienieZasob_ZasobyZasobId",
                table: "ZamowienieZasob",
                column: "ZasobyZasobId");

            migrationBuilder.CreateIndex(
                name: "IX_Zlecenia_WykonawcaId",
                table: "Zlecenia",
                column: "WykonawcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Zlecenia_ZleceniodawcaId",
                table: "Zlecenia",
                column: "ZleceniodawcaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sprzety");

            migrationBuilder.DropTable(
                name: "Wiadomosci");

            migrationBuilder.DropTable(
                name: "ZamowienieZasob");

            migrationBuilder.DropTable(
                name: "Zlecenia");

            migrationBuilder.DropTable(
                name: "Zamowienia");

            migrationBuilder.DropTable(
                name: "Zasoby");

            migrationBuilder.DropTable(
                name: "Uzytkownicy");
        }
    }
}
