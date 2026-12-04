using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IIS_Backend.Migrations
{
    /// <inheritdoc />
    public partial class cena : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "Cena",
                table: "Linija",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cena",
                table: "Linija");
        }
    }
}
