using Microsoft.EntityFrameworkCore.Migrations;
using NpgsqlTypes;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddVacancyIndustryGroupAndCategorySearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION immutable_array_to_string(text[], text) RETURNS text AS $$
                    SELECT array_to_string($1, $2)
                $$ LANGUAGE sql IMMUTABLE PARALLEL SAFE;
                """);

            migrationBuilder.AddColumn<string[]>(
                name: "IndustryGroup",
                table: "Vacancies",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.AlterColumn<NpgsqlTsVector>(
                name: "SearchVector",
                table: "Vacancies",
                type: "tsvector",
                nullable: false,
                computedColumnSql: "to_tsvector('cs_unaccent', \"Title\" || ' ' || \"DescriptionText\" || ' ' || immutable_array_to_string(\"Category\", ' '))",
                stored: true,
                oldClrType: typeof(NpgsqlTsVector),
                oldType: "tsvector")
                .OldAnnotation("Npgsql:TsVectorConfig", "cs_unaccent")
                .OldAnnotation("Npgsql:TsVectorProperties", new[] { "Title", "DescriptionText" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IndustryGroup",
                table: "Vacancies");

            migrationBuilder.AlterColumn<NpgsqlTsVector>(
                name: "SearchVector",
                table: "Vacancies",
                type: "tsvector",
                nullable: false,
                oldClrType: typeof(NpgsqlTsVector),
                oldType: "tsvector",
                oldComputedColumnSql: "to_tsvector('cs_unaccent', \"Title\" || ' ' || \"DescriptionText\" || ' ' || immutable_array_to_string(\"Category\", ' '))")
                .Annotation("Npgsql:TsVectorConfig", "cs_unaccent")
                .Annotation("Npgsql:TsVectorProperties", new[] { "Title", "DescriptionText" });

            migrationBuilder.Sql("DROP FUNCTION IF EXISTS immutable_array_to_string(text[], text);");
        }
    }
}
