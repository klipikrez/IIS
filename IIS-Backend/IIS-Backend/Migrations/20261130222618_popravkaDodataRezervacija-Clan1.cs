using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class popravkaDodataRezervacijaClan1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Opis",
                table: "VrstaLinije",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VoziloId",
                table: "Polazak",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Rezervacija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KodRezervacije = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DatumKreiranja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RokVazenja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ImePutnika = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PrezimePutnika = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    BrojPutnika = table.Column<int>(type: "int", nullable: false),
                    UkupnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    PolazakId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervacija", x => x.Id);
                    table.CheckConstraint("CK_Rezervacija_BrojPutnika", "[BrojPutnika] > 0");
                    table.CheckConstraint("CK_Rezervacija_Rok", "[RokVazenja] >= [DatumKreiranja]");
                    table.ForeignKey(
                        name: "FK_Rezervacija_Polazak_PolazakId",
                        column: x => x.PolazakId,
                        principalTable: "Polazak",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TipMesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipMesta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vozilo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vozilo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Oznaka = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Zauzeto = table.Column<bool>(type: "bit", nullable: false),
                    Kapacitet = table.Column<int>(type: "int", nullable: false),
                    VoziloId = table.Column<int>(type: "int", nullable: false),
                    TipMestaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mesta", x => x.Id);
                    table.CheckConstraint("CK_Mesta_Kapacitet", "[Kapacitet] > 0");
                    table.ForeignKey(
                        name: "FK_Mesta_TipMesta_TipMestaId",
                        column: x => x.TipMestaId,
                        principalTable: "TipMesta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mesta_Vozilo_VoziloId",
                        column: x => x.VoziloId,
                        principalTable: "Vozilo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RezervisanaMesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaId = table.Column<int>(type: "int", nullable: false),
                    MestoId = table.Column<int>(type: "int", nullable: false),
                    Kolicina = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RezervisanaMesta", x => x.Id);
                    table.CheckConstraint("CK_RezervisanaMesta_Kolicina", "[Kolicina] > 0");
                    table.ForeignKey(
                        name: "FK_RezervisanaMesta_Mesta_MestoId",
                        column: x => x.MestoId,
                        principalTable: "Mesta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RezervisanaMesta_Rezervacija_RezervacijaId",
                        column: x => x.RezervacijaId,
                        principalTable: "Rezervacija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Polazak_VoziloId",
                table: "Polazak",
                column: "VoziloId");

            migrationBuilder.CreateIndex(
                name: "IX_Mesta_TipMestaId",
                table: "Mesta",
                column: "TipMestaId");

            migrationBuilder.CreateIndex(
                name: "IX_Mesta_VoziloId_Oznaka",
                table: "Mesta",
                columns: new[] { "VoziloId", "Oznaka" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_KodRezervacije",
                table: "Rezervacija",
                column: "KodRezervacije",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_PolazakId",
                table: "Rezervacija",
                column: "PolazakId");

            migrationBuilder.CreateIndex(
                name: "IX_RezervisanaMesta_MestoId",
                table: "RezervisanaMesta",
                column: "MestoId");

            migrationBuilder.CreateIndex(
                name: "IX_RezervisanaMesta_RezervacijaId_MestoId",
                table: "RezervisanaMesta",
                columns: new[] { "RezervacijaId", "MestoId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Polazak_Vozilo_VoziloId",
                table: "Polazak",
                column: "VoziloId",
                principalTable: "Vozilo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Polazak_Vozilo_VoziloId",
                table: "Polazak");

            migrationBuilder.DropTable(
                name: "RezervisanaMesta");

            migrationBuilder.DropTable(
                name: "Mesta");

            migrationBuilder.DropTable(
                name: "Rezervacija");

            migrationBuilder.DropTable(
                name: "TipMesta");

            migrationBuilder.DropTable(
                name: "Vozilo");

            migrationBuilder.DropIndex(
                name: "IX_Polazak_VoziloId",
                table: "Polazak");

            migrationBuilder.DropColumn(
                name: "VoziloId",
                table: "Polazak");

            migrationBuilder.AlterColumn<string>(
                name: "Opis",
                table: "VrstaLinije",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
