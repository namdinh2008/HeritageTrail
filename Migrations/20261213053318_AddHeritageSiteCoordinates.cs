using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeritageTrail.Migrations
{
    /// <inheritdoc />
    public partial class AddHeritageSiteCoordinates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "HeritageSites",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "HeritageSites",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "HeritageSites");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "HeritageSites");
        }
    }
}
