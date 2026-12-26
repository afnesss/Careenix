using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Careenix.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEnrichmentFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnrichmentFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PromptFragment = table.Column<string>(type: "text", nullable: false),
                    SchemaFragment = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrichmentFields", x => x.Id);
                    table.UniqueConstraint("AK_EnrichmentFields_Name", x => x.Name);
                });

            migrationBuilder.InsertData(
                table: "EnrichmentFields",
                columns: new[] { "Id", "Name", "PromptFragment", "SchemaFragment" },
                values: new object[,]
                {
                    { 1, "education", "The minimum education level required for this position (not the field of study).", "{\n    \"type\": [\"string\", \"null\"],\n    \"enum\": [\"none\", \"basic\", \"secondary\", \"secondary-with-exam\", \"higher-vocational\", \"bachelor\", \"master\", \"doctorate\", null]\n}" },
                    { 2, "employment_type", "Determine the employment type(s) for this position — full-time, part-time, contract, internship, freelance,\ntemporary, or volunteer. Base this on statements in the title or description — the exact word (e.g. \"full-time\")\ndoesn't have to be present; infer it from other clues too, such as a stated weekly hour count (e.g. \"20 hours\nper week\" implies part-time). If more than one type genuinely applies, return all that apply.\n\nA standard permanent full-time position is the norm and is usually left unstated, so if nothing in the text\npoints to a reduced, temporary, or agreement-based arrangement, return \"full-time\".", "{\n    \"type\": \"array\",\n    \"items\": { \"type\": \"string\", \"enum\": [\"full-time\", \"part-time\", \"contract\", \"internship\", \"freelance\", \"temporary\", \"volunteer\"] }\n}" },
                    { 3, "industry", "Classify this position into one or more of the occupation groups allowed by the schema, choosing only from\nthose exact values. Pick the most specific group that genuinely fits: when a specialised IT group applies\n(e.g. \"Frontend Developer\", \"DevOps / Site Reliability Engineer\", \"QA / Test Engineer\"), prefer it over the\nbroad \"Software Developers\" or \"Database & Network Specialists\". Return more than one group only when the\nposition genuinely spans them — do not list near-synonyms as a hedge. If the text does not allow a confident\nclassification, return an empty list rather than guessing.", "{\n    \"type\": \"array\",\n    \"items\": {\n        \"type\": \"string\",\n        \"enum\": [\"Government \\u0026 Public Officials\",\"Executives \\u0026 CEOs\",\"Business \\u0026 Administration Managers\",\"Sales \\u0026 Marketing Managers\",\"Agriculture \\u0026 Fisheries Managers\",\"Manufacturing \\u0026 Construction Managers\",\"IT Managers\",\"Healthcare \\u0026 Education Managers\",\"Hotel \\u0026 Restaurant Managers\",\"Retail \\u0026 Wholesale Managers\",\"Other Services Managers\",\"Physics \\u0026 Earth Sciences\",\"Mathematicians \\u0026 Statisticians\",\"Biology \\u0026 Life Sciences\",\"Engineers\",\"Electrical Engineers\",\"Architects \\u0026 Designers\",\"Doctors\",\"Nurses \\u0026 Midwives\",\"Alternative Medicine Practitioners\",\"Paramedics\",\"Veterinarians\",\"Other Healthcare Professionals\",\"University Lecturers\",\"Vocational Teachers\",\"Secondary School Teachers\",\"Primary \\u0026 Preschool Teachers\",\"Other Teachers \\u0026 Educators\",\"Finance Professionals\",\"Administration Professionals\",\"Sales, Marketing \\u0026 PR Professionals\",\"Software Developers\",\"Database \\u0026 Network Specialists\",\"Lawyers \\u0026 Legal Professionals\",\"Librarians \\u0026 Archivists\",\"Social Workers \\u0026 Clergy\",\"Writers \\u0026 Journalists\",\"Artists \\u0026 Performers\",\"Engineering Technicians\",\"Production \\u0026 Construction Supervisors\",\"Process Control Technicians\",\"Life Science Technicians\",\"Ship \\u0026 Aircraft Technicians\",\"Medical \\u0026 Pharmacy Technicians\",\"Nursing Assistants\",\"Alternative Medicine Assistants\",\"Veterinary Assistants\",\"Other Healthcare Assistants\",\"Financial Technicians\",\"Sales \\u0026 Purchasing Agents\",\"Business Services Agents\",\"Secretaries \\u0026 Administrative Assistants\",\"Government Inspectors\",\"Legal \\u0026 Social Services Assistants\",\"Sports \\u0026 Fitness Instructors\",\"Chefs \\u0026 Creative Assistants\",\"IT Support Technicians\",\"Telecom \\u0026 Broadcasting Technicians\",\"Office Clerks\",\"Secretaries\",\"Data Entry Clerks\",\"Bank Tellers \\u0026 Cashiers\",\"Customer Service Representatives\",\"Accounting Clerks\",\"Logistics \\u0026 Inventory Clerks\",\"Other Office Workers\",\"Frontend Developer\",\"Backend Developer\",\"Full-Stack Developer\",\"Mobile Developer\",\"DevOps / Site Reliability Engineer\",\"QA / Test Engineer\",\"Data Engineer\",\"Data Scientist / ML Engineer\",\"Database Administrator\",\"Network Engineer\",\"System Administrator\",\"IT Support / Helpdesk\",\"Security Engineer\",\"Embedded / Firmware Developer\",\"Hardware Engineer\",\"Project / Product / Portfolio Manager\",\"Quality \\u0026 Process Improvement\",\"Environmental \\u0026 Sustainability\"]\n    }\n}" },
                    { 4, "language", "Determine the language(s) required for this position. For each, report the ISO 639-1 code (e.g. \"en\", \"cs\",\n\"de\") and the required CEFR level (a1-c2), or \"native\" for a native/mother-tongue requirement.\n\nReport a level only when the posting gives real evidence for it. If you are not confident which level is\nmeant, return null. Null is the correct answer here, not a failure. Never guess a level from the absence\nof information, and never infer it from the language the posting itself is written in.\n\nWhen the text does give evidence:\n- basic, passive, reading docs only -> a2\n- intermediate, conversational -> b1\n- communicative, good, working knowledge, fluent, excellent, everyday team/client communication -> b2\n- c1 only if explicitly \"advanced/C1\" AND the role centres on the language (writing, translation,\n    negotiations, sales, support in that language)\n- c2/native only if explicitly stated\n\nA language listed with no qualifier gets level null. Still report the language itself — null means\n\"required, level unknown\", not \"not required\".", "{\n    \"type\": \"array\",\n    \"items\": {\n        \"type\": \"object\",\n        \"properties\": {\n            \"language\": { \"type\": \"string\" },\n            \"level\": { \"type\": [\"string\", \"null\"], \"enum\": [\"a1\", \"a2\", \"b1\", \"b2\", \"c1\", \"c2\", \"native\", null] }\n        },\n        \"required\": [\"language\", \"level\"],\n        \"additionalProperties\": false\n    }\n}" },
                    { 5, "location", "Determine the city or cities and the country code(s) where this position is located. Use\nISO 3166-1 alpha-2 country codes (two-letter, uppercase, e.g. \"CZ\", \"AT\", \"SK\"). If the\nposition is available in multiple cities or countries, list all of them.\nValues under \"Raw location text\" are unparsed source text — extract cities and country\ncodes from it, and from the description. Derive the country code from the city when the\ntext does not state the country (e.g. \"Vienna\" → \"AT\", \"Košice\" → \"SK\", \"Brno\" → \"CZ\").\nWrite city names in English when an established English name exists (e.g. \"Praha\" →\n\"Prague\", \"Wien\" → \"Vienna\", \"Warszawa\" → \"Warsaw\"); otherwise keep the local name.\nDo not repeat any value listed under \"Already known\" — report only ones missing from it.\nA city already listed there under its local name counts as known — do not add its\nEnglish form.", "{\n    \"type\": \"object\",\n    \"properties\": {\n        \"city\": { \"type\": \"array\", \"items\": { \"type\": \"string\" } },\n        \"country_code\": { \"type\": \"array\", \"items\": { \"type\": \"string\" } }\n    },\n    \"required\": [\"city\", \"country_code\"],\n    \"additionalProperties\": false\n}" },
                    { 6, "remote_type", "Determine the work arrangement type(s) for this position — on-site, hybrid, or remote. Base this on explicit\nstatements in the description (e.g. \"fully remote\", \"hybrid, 2 days in the office\", \"on-site only\", \"HO\" —\nshort for \"Home Office\", common in CZ/DE/AT postings, meaning remote). If more\nthan one arrangement genuinely applies, return all that apply. If there isn't enough information to determine\nthis, return an empty list.", "{\n    \"type\": \"array\",\n    \"items\": { \"type\": \"string\", \"enum\": [\"on-site\", \"hybrid\", \"remote\"] }\n}" },
                    { 7, "salary", "Extract the minimum and maximum salary amounts, the currency (as a 3-letter ISO 4217 code, e.g. \"CZK\", \"EUR\"), and\nthe pay period unit. Normalize the currency and unit regardless of the language they are written in (e.g. Czech\n\"měsíčně\" or Slovak \"mesačne\" both mean \"month\"). If only a single salary figure is given, treat it as the minimum\nand leave the maximum as null. Always return the actual plain number the text refers to, never a shorthand or\nabbreviated form — if the text expresses the amount in words or with an abbreviation (e.g. \"one and a half\nthousand\", \"1.5k\"), convert it to the number it represents (e.g. 1500), not the abbreviated figure itself\n(e.g. not 1.5). If no salary information is present, return null for all four fields. If a field is listed\nas already known in the context above, you do not need to determine it — any value you return for it is ignored.", "{\n    \"type\": \"object\",\n    \"properties\": {\n        \"salary_min\": { \"type\": [\"number\", \"null\"] },\n        \"salary_max\": { \"type\": [\"number\", \"null\"] },\n        \"currency\": { \"type\": [\"string\", \"null\"], \"enum\": [\"EUR\", \"USD\", \"GBP\", \"PLN\", \"CZK\", \"CHF\", null] },\n        \"unit\": { \"type\": [\"string\", \"null\"], \"enum\": [\"year\", \"month\", \"week\", \"day\", \"hour\", \"fortnight\", null] }\n    },\n    \"required\": [\"salary_min\", \"salary_max\", \"currency\", \"unit\"],\n    \"additionalProperties\": false\n}" },
                    { 8, "seniority", "Determine the seniority level(s) for this position.\nBase this on explicit keywords in the title or description, on the years of experience required,\nor on the overall context of responsibilities and requirements when no explicit level is stated.\nIf it isn't clear which single level applies, return multiple adjacent levels rather than guessing one.\nIf there isn't enough information to even approximate a level, return an empty list.", "{\n    \"type\": \"array\",\n    \"items\": {\n        \"type\": \"string\",\n        \"enum\": [\"no-experience\", \"trainee\", \"junior\", \"middle\", \"senior\", \"staff\", \"principal\", \"lead\", \"head\"]\n    }\n}" },
                    { 9, "technologies", "List the named technologies, tools, software, frameworks, programming languages and platforms this position\nrequires (e.g. \"react\", \"postgresql\", \"kubernetes\", \"sap\", \"excel\", \"autocad\", \"photoshop\"). Include only\nconcrete named products — never generic skills, personal qualities or qualifications such as \"communication\",\n\"teamwork\", \"computer literacy\" or \"driving licence\". Use the common canonical name in lowercase, without\nversions or suffixes: \"react\" not \"React.js\" or \"React 18\", \"postgresql\" not \"Postgres\", \"c#\" not \"CSharp\".\nList only what the text actually mentions — never infer what a position of this kind usually needs. Return an\nempty list if none are mentioned.", "{\n    \"type\": \"array\",\n    \"items\": { \"type\": \"string\" }\n}" }
                });

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 4,
                column: "LogoUrl",
                value: "/sources/cooljobs.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnrichmentFields");

            migrationBuilder.UpdateData(
                table: "VacancySources",
                keyColumn: "Id",
                keyValue: 4,
                column: "LogoUrl",
                value: "/sources/cooljobs.svg");
        }
    }
}
