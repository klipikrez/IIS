using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class DodavanjeDatumaRodjenjaUPretplatnuKartu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DatumRodjenja",
                table: "PretplatnaKarta",
                type: "date",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatumRodjenja",
                table: "PretplatnaKarta");
        }
    }
}
