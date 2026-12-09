using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_A2_Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProdataPretplatnaKarta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PretplatnaKartaId = table.Column<int>(type: "int", nullable: false),
                    DatumKupovine = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumPocetka = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DatumIsteka = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LinijaId = table.Column<int>(type: "int", nullable: false),
                    TipPretplateId = table.Column<int>(type: "int", nullable: false),
                    KategorijaPutnikaId = table.Column<int>(type: "int", nullable: false),
                    TrajanjeDana = table.Column<int>(type: "int", nullable: false),
                    UkupnaCena = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    ValutaOznaka = table.Column<string>(type: "char(3)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DatumEvidentiranja = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSDATETIME()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdataPretplatnaKarta", x => x.Id);
                    table.CheckConstraint("CK_ProdataPretplatnaKarta_Cena", "[UkupnaCena] >= 0");
                    table.CheckConstraint("CK_ProdataPretplatnaKarta_Datumi", "[DatumIsteka] >= [DatumPocetka]");
                    table.CheckConstraint("CK_ProdataPretplatnaKarta_Trajanje", "[TrajanjeDana] IN (7, 14, 30)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProdataPretplatnaKarta_DatumKupovine",
                table: "ProdataPretplatnaKarta",
                column: "DatumKupovine");

            migrationBuilder.CreateIndex(
                name: "IX_ProdataPretplatnaKarta_PretplatnaKartaId",
                table: "ProdataPretplatnaKarta",
                column: "PretplatnaKartaId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProdataPretplatnaKarta");
        }
    }
}
