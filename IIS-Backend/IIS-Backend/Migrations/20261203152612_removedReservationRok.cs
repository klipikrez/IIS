using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class removedReservationRok : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Rezervacija_Rok",
                table: "Rezervacija");

            migrationBuilder.DropColumn(
                name: "RokVazenja",
                table: "Rezervacija");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RokVazenja",
                table: "Rezervacija",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql("UPDATE [Rezervacija] SET [RokVazenja] = DATEADD(MINUTE, 15, [DatumKreiranja])");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RokVazenja",
                table: "Rezervacija",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Rezervacija_Rok",
                table: "Rezervacija",
                sql: "[RokVazenja] >= [DatumKreiranja]");
        }
    }
}
