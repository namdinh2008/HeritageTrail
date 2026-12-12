using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeritageTrail.Migrations
{
    /// <inheritdoc />
    public partial class AddUserFieldsInvitationsRepliesAndAbout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RepliedAt",
                table: "ContactQueries",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepliedBy",
                table: "ContactQueries",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReplyContent",
                table: "ContactQueries",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "ContactQueries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InterestArea",
                table: "AspNetUsers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Occupation",
                table: "AspNetUsers",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Organization",
                table: "AspNetUsers",
                type: "nvarchar(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactAddress",
                table: "AboutContents",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OurAchievements",
                table: "AboutContents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OurSupporters",
                table: "AboutContents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OurTeam",
                table: "AboutContents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReadAboutUs",
                table: "AboutContents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatWeDo",
                table: "AboutContents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Invitations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    HeritageSiteId = table.Column<int>(type: "int", nullable: false),
                    FriendEmail = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invitations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Invitations_HeritageSites_HeritageSiteId",
                        column: x => x.HeritageSiteId,
                        principalTable: "HeritageSites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContactQueries_UserId",
                table: "ContactQueries",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_HeritageSiteId",
                table: "Invitations",
                column: "HeritageSiteId");

            migrationBuilder.CreateIndex(
                name: "IX_Invitations_UserId",
                table: "Invitations",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactQueries_AspNetUsers_UserId",
                table: "ContactQueries",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactQueries_AspNetUsers_UserId",
                table: "ContactQueries");

            migrationBuilder.DropTable(
                name: "Invitations");

            migrationBuilder.DropIndex(
                name: "IX_ContactQueries_UserId",
                table: "ContactQueries");

            migrationBuilder.DropColumn(
                name: "RepliedAt",
                table: "ContactQueries");

            migrationBuilder.DropColumn(
                name: "RepliedBy",
                table: "ContactQueries");

            migrationBuilder.DropColumn(
                name: "ReplyContent",
                table: "ContactQueries");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "ContactQueries");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "InterestArea",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Occupation",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Organization",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ContactAddress",
                table: "AboutContents");

            migrationBuilder.DropColumn(
                name: "OurAchievements",
                table: "AboutContents");

            migrationBuilder.DropColumn(
                name: "OurSupporters",
                table: "AboutContents");

            migrationBuilder.DropColumn(
                name: "OurTeam",
                table: "AboutContents");

            migrationBuilder.DropColumn(
                name: "ReadAboutUs",
                table: "AboutContents");

            migrationBuilder.DropColumn(
                name: "WhatWeDo",
                table: "AboutContents");
        }
    }
}
