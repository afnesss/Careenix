using System.ComponentModel.DataAnnotations;

namespace Careenix.Data.ValueObjects;

public class CvParseResult
{
    public CvPersonal Personal { get; set; } = new();
    public CvContent Content { get; set; } = new();
}

public class CvPersonal
{
    public string FullName { get; set; } = default!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public List<CvLink> Links { get; set; } = [];
}

public class CvLink
{
    public string Type { get; set; } = default!;
    public string Url { get; set; } = default!;
}

public class CvContent
{
    public string Language { get; set; } = default!;
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string[] SectionOrder { get; set; } = [];
    public List<CvSectionTitle> SectionTitles { get; set; } = [];
    public List<CvExperience> Experience { get; set; } = [];
    public List<CvExperience> Volunteer { get; set; } = [];
    public List<CvEducation> Education { get; set; } = [];
    public List<CvSkill> Skills { get; set; } = [];
    public List<CvLanguage> Languages { get; set; } = [];
    public List<CvProject> Projects { get; set; } = [];
    public List<CvTitledItem> Certificates { get; set; } = [];
    public List<CvTitledItem> Awards { get; set; } = [];
    public List<CvTitledItem> Publications { get; set; } = [];
    public List<CvTextItem> Interests { get; set; } = [];
    public List<CvCustomSection> CustomSections { get; set; } = [];
}

public class CvSectionTitle
{
    public string Section { get; set; } = default!;
    public string Title { get; set; } = default!;
}

public class CvTextItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Text { get; set; } = default!;
}

public class CvExperience
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = default!;
    public string Company { get; set; } = default!;
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public bool IsRemote { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? StartDate { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? EndDate { get; set; }

    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
    public List<CvTextItem> Highlights { get; set; } = [];
    public string[] Technologies { get; set; } = [];
    public string[] Domains { get; set; } = [];
}

public class CvEducation
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Institution { get; set; } = default!;
    public string? City { get; set; }

    [MaxLength(2)]
    public string? CountryCode { get; set; }

    public string? Degree { get; set; }
    public string? Field { get; set; }

    [AllowedValues("none", "basic", "secondary", "secondary-with-exam",
               "higher-vocational", "bachelor", "master", "doctorate", null)]
    public string? Level { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? StartDate { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? EndDate { get; set; }

    public bool IsCurrent { get; set; }
}

public class CvSkill
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = default!;

    [AllowedValues("technology", "methodology", "competency")]
    public string Category { get; set; } = "competency";
}

public class CvLanguage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Code { get; set; } = default!;

    [AllowedValues("a1", "a2", "b1", "b2", "c1", "c2", "native", null)]
    public string? Level { get; set; }
}

public class CvProject
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = default!;
    public string? Url { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? StartDate { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? EndDate { get; set; }

    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
    public List<CvTextItem> Highlights { get; set; } = [];
    public string[] Technologies { get; set; } = [];
    public string[] Domains { get; set; } = [];
}

public class CvTitledItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = default!;
    public string? Issuer { get; set; }

    [RegularExpression(CvPatterns.Date)]
    public string? Date { get; set; }

    public string? Url { get; set; }
    public string? Description { get; set; }
}

public class CvCustomSection
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = default!;
    public List<CvTextItem> Items { get; set; } = [];
}

public static class CvPatterns
{
    public const string Date = @"^\d{4}(-(0[1-9]|1[0-2]))?$";
}

public static class CvSections
{
    public const string Summary = "summary";
    public const string Experience = "experience";
    public const string Volunteer = "volunteer";
    public const string Education = "education";
    public const string Skills = "skills";
    public const string Languages = "languages";
    public const string Projects = "projects";
    public const string Certificates = "certificates";
    public const string Awards = "awards";
    public const string Publications = "publications";
    public const string Interests = "interests";
    public const string CustomPrefix = "custom:";

    public static readonly string[] All =
    [
        Summary,
        Experience,
        Volunteer,
        Education,
        Skills,
        Languages,
        Projects,
        Certificates,
        Awards,
        Publications,
        Interests,
    ];
}
