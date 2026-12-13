using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeritageTrail.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentUpdatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF COL_LENGTH(N'dbo.Comments', N'UpdatedAt') IS NULL " +
                "ALTER TABLE [dbo].[Comments] ADD [UpdatedAt] datetime2 NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "IF COL_LENGTH(N'dbo.Comments', N'UpdatedAt') IS NOT NULL " +
                "ALTER TABLE [dbo].[Comments] DROP COLUMN [UpdatedAt];");
        }
    }
}
