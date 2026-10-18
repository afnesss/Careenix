using System.Text.Json;
using Careenix.Data.Constants;
using Careenix.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Careenix.Data.Configurations;

public class EnrichmentFieldConfiguration : IEntityTypeConfiguration<EnrichmentField>
{
    public void Configure(EntityTypeBuilder<EnrichmentField> builder)
    {
        builder.HasAlternateKey(field => field.Name);

        builder.Property(field => field.Name).HasMaxLength(50);

        builder.HasData(new EnrichmentField
        {
            Id = 1,
            Name = "education",
            PromptFragment = "The minimum education level required for this position (not the field of study).",
            SchemaFragment = """
            {
                "type": ["string", "null"],
                "enum": ["none", "basic", "secondary", "secondary-with-exam", "higher-vocational", "bachelor", "master", "doctorate", null]
            }
            """
        },
        new()
        {
            Id = 2,
            Name = "employment_type",
            PromptFragment = """
            Determine the employment type(s) for this position — full-time, part-time, contract, internship, freelance,
            temporary, or volunteer. Base this on statements in the title or description — the exact word (e.g. "full-time")
            doesn't have to be present; infer it from other clues too, such as a stated weekly hour count (e.g. "20 hours
            per week" implies part-time). If more than one type genuinely applies, return all that apply.

            A standard permanent full-time position is the norm and is usually left unstated, so if nothing in the text
            points to a reduced, temporary, or agreement-based arrangement, return "full-time".
            """,
            SchemaFragment = """
            {
                "type": "array",
                "items": { "type": "string", "enum": ["full-time", "part-time", "contract", "internship", "freelance", "temporary", "volunteer"] }
            }
            """
        },
        new()
        {
            Id = 3,
            Name = "industry",
            PromptFragment = """
            Classify this position into one or more of the occupation groups allowed by the schema, choosing only from
            those exact values. Pick the most specific group that genuinely fits: when a specialised IT group applies
            (e.g. "Frontend Developer", "DevOps / Site Reliability Engineer", "QA / Test Engineer"), prefer it over the
            broad "Software Developers" or "Database & Network Specialists". Return more than one group only when the
            position genuinely spans them — do not list near-synonyms as a hedge. If the text does not allow a confident
            classification, return an empty list rather than guessing.
            """,
            SchemaFragment = $$"""
            {
                "type": "array",
                "items": {
                    "type": "string",
                    "enum": {{JsonSerializer.Serialize(IscoCategories.Names)}}
                }
            }
            """
        },
        new()
        {
            Id = 4,
            Name = "language",
            PromptFragment = """
            Determine the language(s) required for this position. For each, report the ISO 639-1 code (e.g. "en", "cs",
            "de") and the required CEFR level (a1-c2), or "native" for a native/mother-tongue requirement.

            Report a level only when the posting gives real evidence for it. If you are not confident which level is
            meant, return null. Null is the correct answer here, not a failure. Never guess a level from the absence
            of information, and never infer it from the language the posting itself is written in.

            When the text does give evidence:
            - basic, passive, reading docs only -> a2
            - intermediate, conversational -> b1
            - communicative, good, working knowledge, fluent, excellent, everyday team/client communication -> b2
            - c1 only if explicitly "advanced/C1" AND the role centres on the language (writing, translation,
                negotiations, sales, support in that language)
            - c2/native only if explicitly stated

            A language listed with no qualifier gets level null. Still report the language itself — null means
            "required, level unknown", not "not required".
            """,
            SchemaFragment = """
            {
                "type": "array",
                "items": {
                    "type": "object",
                    "properties": {
                        "language": { "type": "string" },
                        "level": { "type": ["string", "null"], "enum": ["a1", "a2", "b1", "b2", "c1", "c2", "native", null] }
                    },
                    "required": ["language", "level"],
                    "additionalProperties": false
                }
            }
            """
        },
        new()
        {
            Id = 5,
            Name = "location",
            PromptFragment = """
            Determine the city or cities and the country code(s) where this position is located. Use
            ISO 3166-1 alpha-2 country codes (two-letter, uppercase, e.g. "CZ", "AT", "SK"). If the
            position is available in multiple cities or countries, list all of them.
            Values under "Raw location text" are unparsed source text — extract cities and country
            codes from it, and from the description. Derive the country code from the city when the
            text does not state the country (e.g. "Vienna" → "AT", "Košice" → "SK", "Brno" → "CZ").
            Write city names in English when an established English name exists (e.g. "Praha" →
            "Prague", "Wien" → "Vienna", "Warszawa" → "Warsaw"); otherwise keep the local name.
            Do not repeat any value listed under "Already known" — report only ones missing from it.
            A city already listed there under its local name counts as known — do not add its
            English form.
            """,
            SchemaFragment = """
            {
                "type": "object",
                "properties": {
                    "city": { "type": "array", "items": { "type": "string" } },
                    "country_code": { "type": "array", "items": { "type": "string" } }
                },
                "required": ["city", "country_code"],
                "additionalProperties": false
            }
            """
        },
        new()
        {
            Id = 6,
            Name = "remote_type",
            PromptFragment = """
            Determine the work arrangement type(s) for this position — on-site, hybrid, or remote. Base this on explicit
            statements in the description (e.g. "fully remote", "hybrid, 2 days in the office", "on-site only", "HO" —
            short for "Home Office", common in CZ/DE/AT postings, meaning remote). If more
            than one arrangement genuinely applies, return all that apply. If there isn't enough information to determine
            this, return an empty list.
            """,
            SchemaFragment = """
            {
                "type": "array",
                "items": { "type": "string", "enum": ["on-site", "hybrid", "remote"] }
            }
            """
        },
        new()
        {
            Id = 7,
            Name = "salary",
            PromptFragment = """
            Extract the minimum and maximum salary amounts, the currency (as a 3-letter ISO 4217 code, e.g. "CZK", "EUR"), and
            the pay period unit. Normalize the currency and unit regardless of the language they are written in (e.g. Czech
            "měsíčně" or Slovak "mesačne" both mean "month"). If only a single salary figure is given, treat it as the minimum
            and leave the maximum as null. Always return the actual plain number the text refers to, never a shorthand or
            abbreviated form — if the text expresses the amount in words or with an abbreviation (e.g. "one and a half
            thousand", "1.5k"), convert it to the number it represents (e.g. 1500), not the abbreviated figure itself
            (e.g. not 1.5). If no salary information is present, return null for all four fields. If a field is listed
            as already known in the context above, you do not need to determine it — any value you return for it is ignored.
            """,
            SchemaFragment = """
            {
                "type": "object",
                "properties": {
                    "salary_min": { "type": ["number", "null"] },
                    "salary_max": { "type": ["number", "null"] },
                    "currency": { "type": ["string", "null"], "enum": ["EUR", "USD", "GBP", "PLN", "CZK", "CHF", null] },
                    "unit": { "type": ["string", "null"], "enum": ["year", "month", "week", "day", "hour", "fortnight", null] }
                },
                "required": ["salary_min", "salary_max", "currency", "unit"],
                "additionalProperties": false
            }
            """
        },
        new()
        {
            Id = 8,
            Name = "seniority",
            PromptFragment = """
            Determine the seniority level(s) for this position.
            Base this on explicit keywords in the title or description, on the years of experience required,
            or on the overall context of responsibilities and requirements when no explicit level is stated.
            If it isn't clear which single level applies, return multiple adjacent levels rather than guessing one.
            If there isn't enough information to even approximate a level, return an empty list.
            """,
            SchemaFragment = """
            {
                "type": "array",
                "items": {
                    "type": "string",
                    "enum": ["no-experience", "trainee", "junior", "middle", "senior", "staff", "principal", "lead", "head"]
                }
            }
            """
        },
        new()
        {
            Id = 9,
            Name = "technologies",
            PromptFragment = """
            List the named technologies, tools, software, frameworks, programming languages and platforms this position
            requires (e.g. "react", "postgresql", "kubernetes", "sap", "excel", "autocad", "photoshop"). Include only
            concrete named products — never generic skills, personal qualities or qualifications such as "communication",
            "teamwork", "computer literacy" or "driving licence". Use the common canonical name in lowercase, without
            versions or suffixes: "react" not "React.js" or "React 18", "postgresql" not "Postgres", "c#" not "CSharp".
            List only what the text actually mentions — never infer what a position of this kind usually needs. Return an
            empty list if none are mentioned.
            """,
            SchemaFragment = """
            {
                "type": "array",
                "items": { "type": "string" }
            }
            """
        });
    }
}
