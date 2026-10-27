using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTechnologiesPrompt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Languages the candidate must know: lowercase ISO 639-1 code and CEFR level (a1-c2) or \"native\". Skip languages that are only a plus or preferred. Use a stated CEFR level; otherwise map the wording: basic → a2, communicative → b1, or working or fluent → b2, advanced → c1, native or mother tongue → native. If no level is described, level is null but still report the language. Never infer a language or level from the language the posting is written in.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 8,
                column: "PromptFragment",
                value: "Seniority level(s) from keywords or years of experience; if no level is stated, estimate it from responsibilities and requirements. If unsure, return at most 2 adjacent levels. Empty only if there is no clue at all.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 9,
                column: "PromptFragment",
                value: "Concrete technologies, tools, software, frameworks, languages and platforms the position requires (e.g. React, SAP MM, Excel). No generic skills, qualifications or computer literacy (\"Práce s PC\" is not a technology, never return \"PC\", \"internet\" or \"email\"). Official name and capitalization, no versions (\"PostgreSQL\" not \"Postgres\", \"Node.js\" not \"nodejs\", \"C#\" not \"CSharp\"); keep vendor prefixes (\"SAP MM\" not \"MM\"). Only what the text mentions.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Languages the candidate must know, as lowercase ISO 639-1 codes. Skip languages that are only a plus or preferred. Level: only if stated explicitly as CEFR (A1-C2) or \"native\"; otherwise null, also for words like \"good\" or \"fluent\". Never infer a language or level from the language the posting is written in.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 8,
                column: "PromptFragment",
                value: "Seniority level(s) from keywords, years of experience or responsibilities. If unsure, return adjacent levels. Empty if there is no clue.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 9,
                column: "PromptFragment",
                value: "Named technologies, tools and software the position requires (e.g. react, sap, excel). Only concrete products, no generic skills or qualifications. Canonical lowercase name without versions (\"react\" not \"React.js\", \"postgresql\" not \"Postgres\"). Only what the text mentions.");
        }
    }
}
