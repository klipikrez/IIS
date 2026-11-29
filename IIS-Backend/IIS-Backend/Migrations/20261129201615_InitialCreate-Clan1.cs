using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateClan1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Promocija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProcenatPopusta = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    DatumOd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumDo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promocija", x => x.Id);
                    table.CheckConstraint("CK_Promocija_Datum", "[DatumDo] >= [DatumOd]");
                    table.CheckConstraint("CK_Promocija_Popust", "[ProcenatPopusta] > 0 AND [ProcenatPopusta] <= 100");
                });

            migrationBuilder.CreateTable(
                name: "Stanica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Naselje = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stanica", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VrstaLinije",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VrstaLinije", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Linija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RokIzmene = table.Column<int>(type: "int", nullable: true),
                    PolaznaStanicaId = table.Column<int>(type: "int", nullable: false),
                    DolaznaStanicaId = table.Column<int>(type: "int", nullable: false),
                    VrstaLinijeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Linija", x => x.Id);
                    table.CheckConstraint("CK_Linija_RazliciteStanice", "[PolaznaStanicaId] <> [DolaznaStanicaId]");
                    table.ForeignKey(
                        name: "FK_Linija_Stanica_DolaznaStanicaId",
                        column: x => x.DolaznaStanicaId,
                        principalTable: "Stanica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Linija_Stanica_PolaznaStanicaId",
                        column: x => x.PolaznaStanicaId,
                        principalTable: "Stanica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Linija_VrstaLinije_VrstaLinijeId",
                        column: x => x.VrstaLinijeId,
                        principalTable: "VrstaLinije",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Polazak",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VremePolaska = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VremeDolaska = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LinijaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polazak", x => x.Id);
                    table.CheckConstraint("CK_Polazak_Vreme", "[VremeDolaska] > [VremePolaska]");
                    table.ForeignKey(
                        name: "FK_Polazak_Linija_LinijaId",
                        column: x => x.LinijaId,
                        principalTable: "Linija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PromocijaVaziZaLiniju",
                columns: table => new
                {
                    LinijaId = table.Column<int>(type: "int", nullable: false),
                    PromocijaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromocijaVaziZaLiniju", x => new { x.LinijaId, x.PromocijaId });
                    table.ForeignKey(
                        name: "FK_PromocijaVaziZaLiniju_Linija_LinijaId",
                        column: x => x.LinijaId,
                        principalTable: "Linija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PromocijaVaziZaLiniju_Promocija_PromocijaId",
                        column: x => x.PromocijaId,
                        principalTable: "Promocija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stajalista",
                columns: table => new
                {
                    LinijaId = table.Column<int>(type: "int", nullable: false),
                    StanicaId = table.Column<int>(type: "int", nullable: false),
                    Redosled = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stajalista", x => new { x.LinijaId, x.StanicaId });
                    table.CheckConstraint("CK_Stajaliste_Redosled", "[Redosled] > 0");
                    table.ForeignKey(
                        name: "FK_Stajalista_Linija_LinijaId",
                        column: x => x.LinijaId,
                        principalTable: "Linija",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stajalista_Stanica_StanicaId",
                        column: x => x.StanicaId,
                        principalTable: "Stanica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Linija_DolaznaStanicaId",
                table: "Linija",
                column: "DolaznaStanicaId");

            migrationBuilder.CreateIndex(
                name: "IX_Linija_PolaznaStanicaId",
                table: "Linija",
                column: "PolaznaStanicaId");

            migrationBuilder.CreateIndex(
                name: "IX_Linija_VrstaLinijeId",
                table: "Linija",
                column: "VrstaLinijeId");

            migrationBuilder.CreateIndex(
                name: "IX_Polazak_LinijaId",
                table: "Polazak",
                column: "LinijaId");

            migrationBuilder.CreateIndex(
                name: "IX_PromocijaVaziZaLiniju_PromocijaId",
                table: "PromocijaVaziZaLiniju",
                column: "PromocijaId");

            migrationBuilder.CreateIndex(
                name: "IX_Stajalista_LinijaId_Redosled",
                table: "Stajalista",
                columns: new[] { "LinijaId", "Redosled" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stajalista_StanicaId",
                table: "Stajalista",
                column: "StanicaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Polazak");

            migrationBuilder.DropTable(
                name: "PromocijaVaziZaLiniju");

            migrationBuilder.DropTable(
                name: "Stajalista");

            migrationBuilder.DropTable(
                name: "Promocija");

            migrationBuilder.DropTable(
                name: "Linija");

            migrationBuilder.DropTable(
                name: "Stanica");

            migrationBuilder.DropTable(
                name: "VrstaLinije");
        }
    }
}
