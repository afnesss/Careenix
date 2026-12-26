using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class ShortenEnrichmentPrompts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 2,
                column: "PromptFragment",
                value: "Employment type(s). Infer from clues too (e.g. \"20 hours per week\" → part-time). Return several only if they genuinely apply. Default to \"full-time\" if nothing suggests a reduced, temporary or contract arrangement.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 3,
                column: "PromptFragment",
                value: "Occupation group(s). Prefer the most specific group (e.g. \"Frontend Developer\" over \"Software Developers\"). Return several only if the role genuinely spans them, not as near-synonyms. Empty if unclear.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Languages the candidate must know, as lowercase ISO 639-1 codes. Skip languages that are only a plus or preferred. Level: only if stated explicitly as CEFR (A1-C2) or \"native\"; otherwise null, also for words like \"good\" or \"fluent\". Never infer a language or level from the language the posting is written in.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 5,
                column: "PromptFragment",
                value: "Cities and uppercase ISO 3166-1 alpha-2 country codes, from \"Raw location text\" and the description. Derive the country from the city if not stated (Brno → CZ). Use the English city name if one is established (Praha → Prague), otherwise the local name. A city already known under its local name counts as known.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 6,
                column: "PromptFragment",
                value: "Work arrangement(s). \"HO\" (home office) means remote. Return several only if they genuinely apply. Empty if not stated.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 7,
                column: "PromptFragment",
                value: "Salary min/max, ISO 4217 currency and pay period. A single figure is the min, max null. Return the full number, expanding shorthand (\"1.5k\" → 1500). All null if no salary. Already known fields are ignored.");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 2,
                column: "PromptFragment",
                value: "Determine the employment type(s) for this position — full-time, part-time, contract, internship, freelance,\ntemporary, or volunteer. Base this on statements in the title or description — the exact word (e.g. \"full-time\")\ndoesn't have to be present; infer it from other clues too, such as a stated weekly hour count (e.g. \"20 hours\nper week\" implies part-time). If more than one type genuinely applies, return all that apply.\n\nA standard permanent full-time position is the norm and is usually left unstated, so if nothing in the text\npoints to a reduced, temporary, or agreement-based arrangement, return \"full-time\".");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 3,
                column: "PromptFragment",
                value: "Classify this position into one or more of the occupation groups allowed by the schema, choosing only from\nthose exact values. Pick the most specific group that genuinely fits: when a specialised IT group applies\n(e.g. \"Frontend Developer\", \"DevOps / Site Reliability Engineer\", \"QA / Test Engineer\"), prefer it over the\nbroad \"Software Developers\" or \"Database & Network Specialists\". Return more than one group only when the\nposition genuinely spans them — do not list near-synonyms as a hedge. If the text does not allow a confident\nclassification, return an empty list rather than guessing.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 4,
                column: "PromptFragment",
                value: "Determine the language(s) a candidate must know for this position. For each, report the ISO 639-1 code in\nlowercase (e.g. \"en\", \"cs\", \"de\") and the required CEFR level (a1-c2), or \"native\" for a native/mother-tongue\nrequirement.\n\nReport only languages that are required. Skip a language mentioned only as an advantage, a plus, preferred or\nnice to have.\n\nIf the posting states no language requirement, return an empty array.\n\nReport a level only when the posting states it explicitly as a CEFR level (A1, A2, B1, B2, C1, C2), or\nexplicitly asks for a native speaker or mother tongue (\"native\"). In every other case return null, including\ndescriptive words such as \"basic\", \"good\", \"fluent\", \"communicative\" or \"advanced\". Do not translate such\nwords into a CEFR level, do not guess, and never infer a level from the language the posting itself is\nwritten in. Null is the correct answer here, not a failure.\n\nNull means \"required, level unknown\", not \"not required\". Still report the language itself.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 5,
                column: "PromptFragment",
                value: "Determine the city or cities and the country code(s) where this position is located. Use\nISO 3166-1 alpha-2 country codes (two-letter, uppercase, e.g. \"CZ\", \"AT\", \"SK\"). If the\nposition is available in multiple cities or countries, list all of them.\nValues under \"Raw location text\" are unparsed source text — extract cities and country\ncodes from it, and from the description. Derive the country code from the city when the\ntext does not state the country (e.g. \"Vienna\" → \"AT\", \"Košice\" → \"SK\", \"Brno\" → \"CZ\").\nWrite city names in English when an established English name exists (e.g. \"Praha\" →\n\"Prague\", \"Wien\" → \"Vienna\", \"Warszawa\" → \"Warsaw\"); otherwise keep the local name.\nDo not repeat any value listed under \"Already known\" — report only ones missing from it.\nA city already listed there under its local name counts as known — do not add its\nEnglish form.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 6,
                column: "PromptFragment",
                value: "Determine the work arrangement type(s) for this position — on-site, hybrid, or remote. Base this on explicit\nstatements in the description (e.g. \"fully remote\", \"hybrid, 2 days in the office\", \"on-site only\", \"HO\" —\nshort for \"Home Office\", common in CZ/DE/AT postings, meaning remote). If more\nthan one arrangement genuinely applies, return all that apply. If there isn't enough information to determine\nthis, return an empty list.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 7,
                column: "PromptFragment",
                value: "Extract the minimum and maximum salary amounts, the currency (as a 3-letter ISO 4217 code, e.g. \"CZK\", \"EUR\"), and\nthe pay period unit. Normalize the currency and unit regardless of the language they are written in (e.g. Czech\n\"měsíčně\" or Slovak \"mesačne\" both mean \"month\"). If only a single salary figure is given, treat it as the minimum\nand leave the maximum as null. Always return the actual plain number the text refers to, never a shorthand or\nabbreviated form — if the text expresses the amount in words or with an abbreviation (e.g. \"one and a half\nthousand\", \"1.5k\"), convert it to the number it represents (e.g. 1500), not the abbreviated figure itself\n(e.g. not 1.5). If no salary information is present, return null for all four fields. If a field is listed\nas already known in the context above, you do not need to determine it — any value you return for it is ignored.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 8,
                column: "PromptFragment",
                value: "Determine the seniority level(s) for this position.\nBase this on explicit keywords in the title or description, on the years of experience required,\nor on the overall context of responsibilities and requirements when no explicit level is stated.\nIf it isn't clear which single level applies, return multiple adjacent levels rather than guessing one.\nIf there isn't enough information to even approximate a level, return an empty list.");

            migrationBuilder.UpdateData(
                table: "EnrichmentFields",
                keyColumn: "Id",
                keyValue: 9,
                column: "PromptFragment",
                value: "List the named technologies, tools, software, frameworks, programming languages and platforms this position\nrequires (e.g. \"react\", \"postgresql\", \"kubernetes\", \"sap\", \"excel\", \"autocad\", \"photoshop\"). Include only\nconcrete named products — never generic skills, personal qualities or qualifications such as \"communication\",\n\"teamwork\", \"computer literacy\" or \"driving licence\". Use the common canonical name in lowercase, without\nversions or suffixes: \"react\" not \"React.js\" or \"React 18\", \"postgresql\" not \"Postgres\", \"c#\" not \"CSharp\".\nList only what the text actually mentions — never infer what a position of this kind usually needs. Return an\nempty list if none are mentioned.");
        }
    }
}
