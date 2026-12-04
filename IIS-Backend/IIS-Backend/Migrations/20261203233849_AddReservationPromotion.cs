using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationPromotion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PromocijaId",
                table: "Rezervacija",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervacija_PromocijaId",
                table: "Rezervacija",
                column: "PromocijaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rezervacija_Promocija_PromocijaId",
                table: "Rezervacija",
                column: "PromocijaId",
                principalTable: "Promocija",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rezervacija_Promocija_PromocijaId",
                table: "Rezervacija");

            migrationBuilder.DropIndex(
                name: "IX_Rezervacija_PromocijaId",
                table: "Rezervacija");

            migrationBuilder.DropColumn(
                name: "PromocijaId",
                table: "Rezervacija");
        }
    }
}
