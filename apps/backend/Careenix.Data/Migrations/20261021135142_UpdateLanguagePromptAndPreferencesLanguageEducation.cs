using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLanguagePromptAndPreferencesLanguageEducation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "LanguageNew",
                table: "Vacancies",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.Sql("""
            UPDATE "Vacancies"
            SET "LanguageNew" = ARRAY(
                SELECT CASE
                    WHEN e->>'Level' IS NULL THEN lower(e->>'Language')
                    ELSE lower(e->>'Language') || '-' || lower(e->>'Level')
                END
                FROM jsonb_array_elements("Language") e
            )
            WHERE jsonb_typeof("Language") = 'array';
            """);

            migrationBuilder.DropColumn(name: "Language", table: "Vacancies");

            migrationBuilder.RenameColumn(name: "LanguageNew", table: "Vacancies", newName: "Language");

            migrationBuilder.AddColumn<string>(
                name: "Education",
                table: "UserPreferences",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string[]>(
                name: "Language",
                table: "UserPreferences",
                type: "text[]",
                nullable: false,
                defaultValue: new string[0]);

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Determine the language(s) a candidate must know for this position. For each, report the ISO 639-1 code in\nlowercase (e.g. \"en\", \"cs\", \"de\") and the required CEFR level (a1-c2), or \"native\" for a native/mother-tongue\nrequirement.\n\nReport only languages that are required. Skip a language mentioned only as an advantage, a plus, preferred or\nnice to have.\n\nIf the posting states no language requirement, return an empty array.\n\nReport a level only when the posting states it explicitly as a CEFR level (A1, A2, B1, B2, C1, C2), or\nexplicitly asks for a native speaker or mother tongue (\"native\"). In every other case return null, including\ndescriptive words such as \"basic\", \"good\", \"fluent\", \"communicative\" or \"advanced\". Do not translate such\nwords into a CEFR level, do not guess, and never infer a level from the language the posting itself is\nwritten in. Null is the correct answer here, not a failure.\n\nNull means \"required, level unknown\", not \"not required\". Still report the language itself.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Education",
                table: "UserPreferences");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "UserPreferences");

            migrationBuilder.AddColumn<string>(
                name: "LanguageOld",
                table: "Vacancies",
                type: "jsonb",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.Sql("""
            UPDATE "Vacancies"
            SET "LanguageOld" = COALESCE((
                SELECT jsonb_agg(jsonb_build_object(
                    'Language', split_part(t, '-', 1),
                    'Level', NULLIF(split_part(t, '-', 2), '')))
                FROM unnest("Language") t
            ), '[]'::jsonb);
            """);

            migrationBuilder.DropColumn(name: "Language", table: "Vacancies");

            migrationBuilder.RenameColumn(name: "LanguageOld", table: "Vacancies", newName: "Language");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Determine the language(s) required for this position. For each, report the ISO 639-1 code (e.g. \"en\", \"cs\",\n\"de\") and the required CEFR level (a1-c2), or \"native\" for a native/mother-tongue requirement.\n\nReport a level only when the posting gives real evidence for it. If you are not confident which level is\nmeant, return null. Null is the correct answer here, not a failure. Never guess a level from the absence\nof information, and never infer it from the language the posting itself is written in.\n\nWhen the text does give evidence:\n- basic, passive, reading docs only -> a2\n- intermediate, conversational -> b1\n- communicative, good, working knowledge, fluent, excellent, everyday team/client communication -> b2\n- c1 only if explicitly \"advanced/C1\" AND the role centres on the language (writing, translation,\n    negotiations, sales, support in that language)\n- c2/native only if explicitly stated\n\nA language listed with no qualifier gets level null. Still report the language itself — null means\n\"required, level unknown\", not \"not required\".");
        }
    }
}
