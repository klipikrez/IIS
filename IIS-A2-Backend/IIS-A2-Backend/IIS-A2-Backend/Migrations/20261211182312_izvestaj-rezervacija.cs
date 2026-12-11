using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_A2_Backend.Migrations
{
    /// <inheritdoc />
    public partial class izvestajrezervacija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KreiranaRezervacija",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervacijaId = table.Column<int>(type: "int", nullable: false),
                    DatumKreiranja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmailPutnika = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UkupnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PolazakId = table.Column<int>(type: "int", nullable: false),
                    DatumEvidentiranja = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KreiranaRezervacija", x => x.Id);
                    table.CheckConstraint("CK_KreiranaRezervacija_UkupnaCena", "[UkupnaCena] IS NULL OR [UkupnaCena] >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_KreiranaRezervacija_DatumKreiranja",
                table: "KreiranaRezervacija",
                column: "DatumKreiranja");

            migrationBuilder.CreateIndex(
                name: "IX_KreiranaRezervacija_RezervacijaId",
                table: "KreiranaRezervacija",
                column: "RezervacijaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KreiranaRezervacija");
        }
    }
}
