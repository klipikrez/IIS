using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Cenovnik_Migracije : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PutnikId",
                table: "Rezervacija",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ValutaId",
                table: "Rezervacija",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Opis",
                table: "Linija",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Karta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaId = table.Column<int>(type: "int", nullable: false),
                    DatumIzdavanja = table.Column<DateTime>(type: "datetime2(0)", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    QrKod = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Karta", x => x.Id);
                    table.CheckConstraint("CK_Karta_Status", "[status] IN (N'Aktivna', N'Ponistena', N'Iskoriscena')");
                    table.ForeignKey(
                        name: "FK_Karta_Rezervacija_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KategorijaPutnika",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MinimalneGodine = table.Column<int>(type: "int", nullable: true),
                    MaksimalneGodine = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "U obradi")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategorijaPutnika", x => x.Id);
                    table.CheckConstraint("CK_KategorijaPutnika_Godine", "([minimalneGodine] IS NULL OR [minimalneGodine] >= 0) AND ([maksimalneGodine] IS NULL OR [maksimalneGodine] >= 0) AND ([minimalneGodine] IS NULL OR [maksimalneGodine] IS NULL OR [minimalneGodine] <= [maksimalneGodine])");
                    table.CheckConstraint("CK_KategorijaPutnika_Status", "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

            migrationBuilder.CreateTable(
                name: "PromoKod",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    RezervacijaId = table.Column<int>(type: "int", nullable: false),
                    ProcenatPopusta = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DatumKreiranja = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    DatumIsteka = table.Column<DateTime>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromoKod", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromoKod_Rezervacija_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Putnik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    DatumRodjenja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmailPotvrdjen = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Putnik", x => x.Id);
                    table.CheckConstraint("CK_Putnik_Email", "[email] LIKE N'%_@_%._%'");
                });

            migrationBuilder.CreateTable(
                name: "TipPretplate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TrajanjeDana = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "U obradi")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipPretplate", x => x.Id);
                    table.CheckConstraint("CK_TipPretplate_Status", "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                    table.CheckConstraint("CK_TipPretplate_Trajanje", "[trajanjeDana] IN (7, 14, 30)");
                });

            migrationBuilder.CreateTable(
                name: "Valuta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Oznaka = table.Column<string>(type: "char(3)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "U obradi")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Valuta", x => x.Id);
                    table.CheckConstraint("CK_Valuta_Status", "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

            migrationBuilder.CreateTable(
                name: "StavkaRezervacije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaId = table.Column<int>(type: "int", nullable: false),
                    KategorijaPutnikaId = table.Column<int>(type: "int", nullable: false),
                    BrojPutnika = table.Column<int>(type: "int", nullable: false),
                    JedinicnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StavkaRezervacije", x => x.Id);
                    table.CheckConstraint("CK_StavkaRezervacije_BrojPutnika", "[brojPutnika] > 0");
                    table.CheckConstraint("CK_StavkaRezervacije_JedinicnaCena", "[jedinicnaCena] >= 0");
                    table.ForeignKey(
                        name: "FK_StavkaRezervacije_KategorijaPutnika_KategorijaPutnikaId",
                        column: x => x.KategorijaPutnikaId,
                        principalTable: "KategorijaPutnika",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StavkaRezervacije_Rezervacija_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cenovnik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LinijaId = table.Column<int>(type: "int", nullable: false),
                    KategorijaPutnikaId = table.Column<int>(type: "int", nullable: false),
                    TipPretplateId = table.Column<int>(type: "int", nullable: true),
                    ValutaId = table.Column<int>(type: "int", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    DatumVazenjaOd = table.Column<DateTime>(type: "date", nullable: false),
                    DatumVazenjaDo = table.Column<DateTime>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "U obradi"),
                    LinijaId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cenovnik", x => x.Id);
                    table.CheckConstraint("CK_Cenovnik_Cena", "[cena] >= 0");
                    table.CheckConstraint("CK_Cenovnik_Datumi", "[datumVazenjaDo] IS NULL OR [datumVazenjaDo] >= [datumVazenjaOd]");
                    table.CheckConstraint("CK_Cenovnik_Status", "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                    table.ForeignKey(
                        name: "FK_Cenovnik_KategorijaPutnika_KategorijaPutnikaId",
                        column: x => x.KategorijaPutnikaId,
                        principalTable: "KategorijaPutnika",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cenovnik_Linija_LinijaId",
                        column: x => x.LinijaId,
                        principalTable: "Linija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cenovnik_Linija_LinijaId1",
                        column: x => x.LinijaId1,
                        principalTable: "Linija",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Cenovnik_TipPretplate_TipPretplateId",
                        column: x => x.TipPretplateId,
                        principalTable: "TipPretplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cenovnik_Valuta_ValutaId",
                        column: x => x.ValutaId,
                        principalTable: "Valuta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PretplatnaKarta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BrojKarte = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    PutnikId = table.Column<int>(type: "int", nullable: false),
                    LinijaId = table.Column<int>(type: "int", nullable: false),
                    TipPretplateId = table.Column<int>(type: "int", nullable: false),
                    KategorijaPutnikaId = table.Column<int>(type: "int", nullable: false),
                    CenovnikId = table.Column<int>(type: "int", nullable: false),
                    DatumKupovine = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()"),
                    DatumPocetka = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumIsteka = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UkupnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Aktivna"),
                    LinijaId1 = table.Column<int>(type: "int", nullable: true),
                    PutnikId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PretplatnaKarta", x => x.Id);
                    table.CheckConstraint("CK_PretplatnaKarta_Cena", "[ukupnaCena] >= 0");
                    table.CheckConstraint("CK_PretplatnaKarta_Datumi", "[datumIsteka] >= [datumPocetka]");
                    table.CheckConstraint("CK_PretplatnaKarta_Status", "[status] IN (N'Istekla', N'Otkazana', N'Pasivna', N'Aktivna')");
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_Cenovnik_CenovnikId",
                        column: x => x.CenovnikId,
                        principalTable: "Cenovnik",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_KategorijaPutnika_KategorijaPutnikaId",
                        column: x => x.KategorijaPutnikaId,
                        principalTable: "KategorijaPutnika",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_Linija_LinijaId",
                        column: x => x.LinijaId,
                        principalTable: "Linija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_Linija_LinijaId1",
                        column: x => x.LinijaId1,
                        principalTable: "Linija",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_Putnik_PutnikId",
                        column: x => x.PutnikId,
                        principalTable: "Putnik",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_Putnik_PutnikId1",
                        column: x => x.PutnikId1,
                        principalTable: "Putnik",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PretplatnaKarta_TipPretplate_TipPretplateId",
                        column: x => x.TipPretplateId,
                        principalTable: "TipPretplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_PutnikId",
                table: "Rezervacija",
                column: "PutnikId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_ValutaId",
                table: "Rezervacija",
                column: "ValutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cenovnik_KategorijaPutnikaId",
                table: "Cenovnik",
                column: "KategorijaPutnikaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cenovnik_LinijaId",
                table: "Cenovnik",
                column: "LinijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cenovnik_LinijaId1",
                table: "Cenovnik",
                column: "LinijaId1");

            migrationBuilder.CreateIndex(
                name: "IX_Cenovnik_TipPretplateId",
                table: "Cenovnik",
                column: "TipPretplateId");

            migrationBuilder.CreateIndex(
                name: "IX_Cenovnik_ValutaId",
                table: "Cenovnik",
                column: "ValutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Karta_QrKod",
                table: "Karta",
                column: "QrKod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Karta_RezervacijaId",
                table: "Karta",
                column: "RezervacijaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KategorijaPutnika_Naziv",
                table: "KategorijaPutnika",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_BrojKarte",
                table: "PretplatnaKarta",
                column: "BrojKarte",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_CenovnikId",
                table: "PretplatnaKarta",
                column: "CenovnikId");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_KategorijaPutnikaId",
                table: "PretplatnaKarta",
                column: "KategorijaPutnikaId");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_LinijaId",
                table: "PretplatnaKarta",
                column: "LinijaId");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_LinijaId1",
                table: "PretplatnaKarta",
                column: "LinijaId1");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_PutnikId",
                table: "PretplatnaKarta",
                column: "PutnikId");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_PutnikId1",
                table: "PretplatnaKarta",
                column: "PutnikId1");

            migrationBuilder.CreateIndex(
                name: "IX_PretplatnaKarta_TipPretplateId",
                table: "PretplatnaKarta",
                column: "TipPretplateId");

            migrationBuilder.CreateIndex(
                name: "IX_PromoKod_Kod",
                table: "PromoKod",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PromoKod_RezervacijaId",
                table: "PromoKod",
                column: "RezervacijaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Putnik_Email",
                table: "Putnik",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StavkaRezervacije_KategorijaPutnikaId",
                table: "StavkaRezervacije",
                column: "KategorijaPutnikaId");

            migrationBuilder.CreateIndex(
                name: "IX_StavkaRezervacije_RezervacijaId",
                table: "StavkaRezervacije",
                column: "RezervacijaId");

            migrationBuilder.CreateIndex(
                name: "IX_TipPretplate_Naziv",
                table: "TipPretplate",
                column: "Naziv",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Valuta_Oznaka",
                table: "Valuta",
                column: "Oznaka",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervacija_Putnik_PutnikId",
                table: "Rezervacija",
                column: "PutnikId",
                principalTable: "Putnik",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervacija_Valuta_ValutaId",
                table: "Rezervacija",
                column: "ValutaId",
                principalTable: "Valuta",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rezervacija_Putnik_PutnikId",
                table: "Rezervacija");

            migrationBuilder.DropForeignKey(
                name: "FK_Rezervacija_Valuta_ValutaId",
                table: "Rezervacija");

            migrationBuilder.DropTable(
                name: "Karta");

            migrationBuilder.DropTable(
                name: "PretplatnaKarta");

            migrationBuilder.DropTable(
                name: "PromoKod");

            migrationBuilder.DropTable(
                name: "StavkaRezervacije");

            migrationBuilder.DropTable(
                name: "Cenovnik");

            migrationBuilder.DropTable(
                name: "Putnik");

            migrationBuilder.DropTable(
                name: "KategorijaPutnika");

            migrationBuilder.DropTable(
                name: "TipPretplate");

            migrationBuilder.DropTable(
                name: "Valuta");

            migrationBuilder.DropIndex(
                name: "IX_Rezervacija_PutnikId",
                table: "Rezervacija");

            migrationBuilder.DropIndex(
                name: "IX_Rezervacija_ValutaId",
                table: "Rezervacija");

            migrationBuilder.DropColumn(
                name: "PutnikId",
                table: "Rezervacija");

            migrationBuilder.DropColumn(
                name: "ValutaId",
                table: "Rezervacija");

            migrationBuilder.AlterColumn<string>(
                name: "Opis",
                table: "Linija",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);
        }
    }
}
