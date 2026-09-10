using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateVacancySchemaAndSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Vacancies",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");

            migrationBuilder.Sql(@"
                ALTER TEXT SEARCH CONFIGURATION cs_unaccent
                    ALTER MAPPING FOR asciiword, asciihword, hword_asciipart, word, hword, hword_part
                    WITH unaccent, english_stopwords, simple;
            ");

            migrationBuilder.Sql(@"UPDATE ""Vacancies"" SET ""Title"" = ""Title"";");

            migrationBuilder.InsertData(
                table: "VacancySources",
                columns: new[] { "Id", "BaseUrl", "IsEnabled", "Key", "LastError", "LastItemsCount", "LastRunAt", "LastSuccessAt", "LogoUrl", "Name" },
                values: new object[] { 5, "https://himalayas.app", true, "himalayas", null, null, null, null, "/sources/himalayas.svg", "Himalayas" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.Sql(@"
                ALTER TEXT SEARCH CONFIGURATION cs_unaccent
                    ALTER MAPPING FOR word, hword, hword_part
                    WITH unaccent, english_stopwords, simple;
            ");

            migrationBuilder.Sql(@"UPDATE ""Vacancies"" SET ""Title"" = ""Title"";");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedAt",
                table: "Vacancies",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
