using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeritageTrail.Migrations
{
    /// <inheritdoc />
    public partial class AddHeritageDetailsAndOtherLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArchitectureSignificance",
                table: "HeritageSites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HistoricalBackground",
                table: "HeritageSites",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "HeritageSites",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "HeritageSiteRelations",
                columns: table => new
                {
                    SourceSiteId = table.Column<int>(type: "int", nullable: false),
                    RelatedSiteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeritageSiteRelations", x => new { x.SourceSiteId, x.RelatedSiteId });
                    table.ForeignKey(
                        name: "FK_HeritageSiteRelations_HeritageSites_RelatedSiteId",
                        column: x => x.RelatedSiteId,
                        principalTable: "HeritageSites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HeritageSiteRelations_HeritageSites_SourceSiteId",
                        column: x => x.SourceSiteId,
                        principalTable: "HeritageSites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OtherLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtherLocations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HeritageSiteRelations_RelatedSiteId",
                table: "HeritageSiteRelations",
                column: "RelatedSiteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HeritageSiteRelations");

            migrationBuilder.DropTable(
                name: "OtherLocations");

            migrationBuilder.DropColumn(
                name: "ArchitectureSignificance",
                table: "HeritageSites");

            migrationBuilder.DropColumn(
                name: "HistoricalBackground",
                table: "HeritageSites");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "HeritageSites");
        }
    }
}
