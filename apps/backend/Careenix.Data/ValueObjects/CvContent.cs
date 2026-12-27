namespace Careenix.Data.ValueObjects;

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
    public List<CvSkillGroup> Skills { get; set; } = [];
    public List<CvLanguage> Languages { get; set; } = [];
    public List<CvProject> Projects { get; set; } = [];
    public List<CvTitledItem> Certificates { get; set; } = [];
    public List<CvTitledItem> Awards { get; set; } = [];
    public List<CvTitledItem> Publications { get; set; } = [];
    public List<CvTextItem> Interests { get; set; } = [];
    public List<CvCustomSection> CustomSections { get; set; } = [];
}
