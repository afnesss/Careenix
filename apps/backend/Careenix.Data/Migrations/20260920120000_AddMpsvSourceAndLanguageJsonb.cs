using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMpsvSourceAndLanguageJsonb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER TABLE ""Vacancies"" ALTER COLUMN ""Language"" DROP DEFAULT;");

            migrationBuilder.Sql(@"
                ALTER TABLE ""Vacancies""
                ALTER COLUMN ""Language"" TYPE jsonb
                USING CASE
                    WHEN ""Language"" IS NULL OR ""Language"" = '' THEN '[]'::jsonb
                    ELSE '[]'::jsonb
                END;
            ");

            migrationBuilder.Sql(@"ALTER TABLE ""Vacancies"" ALTER COLUMN ""Language"" SET NOT NULL;");

            migrationBuilder.InsertData(
                table: "VacancySources",
                columns: new[] { "Id", "BaseUrl", "IsEnabled", "Key", "LastError", "LastItemsCount", "LastRunAt", "LastSuccessAt", "LogoUrl", "Name" },
                values: new object[] { 6, "https://data.mpsv.cz", true, "mpsv", null, null, null, null, "/sources/mpsv.png", "MPSV" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.Sql(@"
                ALTER TABLE ""Vacancies""
                ALTER COLUMN ""Language"" TYPE character varying(10)
                USING NULL;
            ");

            migrationBuilder.Sql(@"ALTER TABLE ""Vacancies"" ALTER COLUMN ""Language"" DROP NOT NULL;");
        }
    }
}
