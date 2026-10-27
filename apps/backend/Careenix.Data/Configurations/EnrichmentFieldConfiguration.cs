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
            Employment type(s). Infer from clues too (e.g. "20 hours per week" → part-time). Return several only if they genuinely apply. Default to "full-time" if nothing suggests a reduced, temporary or contract arrangement.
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
            Occupation group(s). Prefer the most specific group (e.g. "Frontend Developer" over "Software Developers"). Return several only if the role genuinely spans them, not as near-synonyms. Empty if unclear.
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
            Languages the candidate must know: lowercase ISO 639-1 code and CEFR level (a1-c2) or "native". Skip languages that are only a plus or preferred. Use a stated CEFR level; otherwise map the wording: basic → a2, communicative → b1, or working or fluent → b2, advanced → c1, native or mother tongue → native. If no level is described, level is null but still report the language. Never infer a language or level from the language the posting is written in.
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
            Cities and uppercase ISO 3166-1 alpha-2 country codes, from "Raw location text" and the description. Derive the country from the city if not stated (Brno → CZ). Use the English city name if one is established (Praha → Prague), otherwise the local name. A city already known under its local name counts as known.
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
            Work arrangement(s). "HO" (home office) means remote. Return several only if they genuinely apply. Empty if not stated.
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
            Salary min/max, ISO 4217 currency and pay period. A single figure is the min, max null. Return the full number, expanding shorthand ("1.5k" → 1500). All null if no salary. Already known fields are ignored.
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
            Seniority level(s) from keywords or years of experience; if no level is stated, estimate it from responsibilities and requirements. If unsure, return at most 2 adjacent levels. Empty only if there is no clue at all.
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
            Concrete technologies, tools, software, frameworks, languages and platforms the position requires (e.g. React, SAP MM, Excel). No generic skills, qualifications or computer literacy ("Práce s PC" is not a technology, never return "PC", "internet" or "email"). Official name and capitalization, no versions ("PostgreSQL" not "Postgres", "Node.js" not "nodejs", "C#" not "CSharp"); keep vendor prefixes ("SAP MM" not "MM"). Only what the text mentions.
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
