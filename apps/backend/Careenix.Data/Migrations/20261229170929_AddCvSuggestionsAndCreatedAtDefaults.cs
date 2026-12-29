using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCvSuggestionsAndCreatedAtDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cv_BaseCvId_VacancyId",
                table: "Cv");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VacancyBriefs",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VacancyAnalyses",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<string>(
                name: "Suggestions",
                table: "VacancyAnalyses",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.CreateIndex(
                name: "IX_Cv_BaseCvId",
                table: "Cv",
                column: "BaseCvId");

            migrationBuilder.Sql("""
                UPDATE "VacancyAnalyses" SET "CreatedAt" = "AnalyzedAt" WHERE "CreatedAt" = '-infinity';
                UPDATE "VacancyBriefs" b SET "CreatedAt" = COALESCE(
                    (SELECT MIN(a."AnalyzedAt") FROM "VacancyAnalyses" a WHERE a."BriefId" = b."Id"), NOW())
                WHERE b."CreatedAt" = '-infinity';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cv_BaseCvId",
                table: "Cv");

            migrationBuilder.DropColumn(
                name: "Suggestions",
                table: "VacancyAnalyses");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VacancyBriefs",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "VacancyAnalyses",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.CreateIndex(
                name: "IX_Cv_BaseCvId_VacancyId",
                table: "Cv",
                columns: new[] { "BaseCvId", "VacancyId" },
                unique: true);
        }
    }
}
