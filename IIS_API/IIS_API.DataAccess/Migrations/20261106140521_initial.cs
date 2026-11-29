using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_API.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Drzavas",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Drzavas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Konferencijas",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Lokacija = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Konferencijas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Predavacs",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predavacs", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PromoKods",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StatusPromoKoda = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoKods", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Valutas",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Kod = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valutas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Dans",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Datum = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Kapacitet = table.Column<int>(type: "int", nullable: false),
                    KonferencijaID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dans", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Dans_Konferencijas_KonferencijaID",
                        column: x => x.KonferencijaID,
                        principalTable: "Konferencijas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prijavas",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatumKreiranja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JeAktivna = table.Column<bool>(type: "bit", nullable: false),
                    Sifra = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrojTelefona = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UkupnaCena = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValutaID = table.Column<long>(type: "bigint", nullable: false),
                    DrzavaID = table.Column<long>(type: "bigint", nullable: false),
                    KreiranPromoKodID = table.Column<long>(type: "bigint", nullable: false),
                    IskoriscenPromoKodID = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prijavas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Prijavas_Drzavas_DrzavaID",
                        column: x => x.DrzavaID,
                        principalTable: "Drzavas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prijavas_PromoKods_IskoriscenPromoKodID",
                        column: x => x.IskoriscenPromoKodID,
                        principalTable: "PromoKods",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prijavas_PromoKods_KreiranPromoKodID",
                        column: x => x.KreiranPromoKodID,
                        principalTable: "PromoKods",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prijavas_Valutas_ValutaID",
                        column: x => x.ValutaID,
                        principalTable: "Valutas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Predavanjes",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tema = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TipPredavanja = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VremePocetka = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrajanjeUMinutima = table.Column<int>(type: "int", nullable: false),
                    DanID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predavanjes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Predavanjes_Dans_DanID",
                        column: x => x.DanID,
                        principalTable: "Dans",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrijavaDans",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrijavaID = table.Column<long>(type: "bigint", nullable: false),
                    DanID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijavaDans", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PrijavaDans_Dans_DanID",
                        column: x => x.DanID,
                        principalTable: "Dans",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrijavaDans_Prijavas_PrijavaID",
                        column: x => x.PrijavaID,
                        principalTable: "Prijavas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PredavacPredavanje",
                columns: table => new
                {
                    PredavacsID = table.Column<long>(type: "bigint", nullable: false),
                    PredavanjesID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PredavacPredavanje", x => new { x.PredavacsID, x.PredavanjesID });
                    table.ForeignKey(
                        name: "FK_PredavacPredavanje_Predavacs_PredavacsID",
                        column: x => x.PredavacsID,
                        principalTable: "Predavacs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PredavacPredavanje_Predavanjes_PredavanjesID",
                        column: x => x.PredavanjesID,
                        principalTable: "Predavanjes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dans_KonferencijaID",
                table: "Dans",
                column: "KonferencijaID");

            migrationBuilder.CreateIndex(
                name: "IX_Drzavas_Naziv",
                table: "Drzavas",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PredavacPredavanje_PredavanjesID",
                table: "PredavacPredavanje",
                column: "PredavanjesID");

            migrationBuilder.CreateIndex(
                name: "IX_Predavanjes_DanID",
                table: "Predavanjes",
                column: "DanID");

            migrationBuilder.CreateIndex(
                name: "IX_Predavanjes_Tema",
                table: "Predavanjes",
                column: "Tema",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrijavaDans_DanID",
                table: "PrijavaDans",
                column: "DanID");

            migrationBuilder.CreateIndex(
                name: "IX_PrijavaDans_PrijavaID_DanID",
                table: "PrijavaDans",
                columns: new[] { "PrijavaID", "DanID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prijavas_DrzavaID",
                table: "Prijavas",
                column: "DrzavaID");

            migrationBuilder.CreateIndex(
                name: "IX_Prijavas_IskoriscenPromoKodID",
                table: "Prijavas",
                column: "IskoriscenPromoKodID",
                unique: true,
                filter: "[IskoriscenPromoKodID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Prijavas_KreiranPromoKodID",
                table: "Prijavas",
                column: "KreiranPromoKodID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prijavas_Sifra",
                table: "Prijavas",
                column: "Sifra",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prijavas_ValutaID",
                table: "Prijavas",
                column: "ValutaID");

            migrationBuilder.CreateIndex(
                name: "IX_PromoKods_Kod",
                table: "PromoKods",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Valutas_Kod",
                table: "Valutas",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Valutas_Naziv",
                table: "Valutas",
                column: "Naziv",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PredavacPredavanje");

            migrationBuilder.DropTable(
                name: "PrijavaDans");

            migrationBuilder.DropTable(
                name: "Predavacs");

            migrationBuilder.DropTable(
                name: "Predavanjes");

            migrationBuilder.DropTable(
                name: "Prijavas");

            migrationBuilder.DropTable(
                name: "Dans");

            migrationBuilder.DropTable(
                name: "Drzavas");

            migrationBuilder.DropTable(
                name: "PromoKods");

            migrationBuilder.DropTable(
                name: "Valutas");

            migrationBuilder.DropTable(
                name: "Konferencijas");
        }
    }
}
