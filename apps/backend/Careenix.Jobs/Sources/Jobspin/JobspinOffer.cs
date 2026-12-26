namespace Careenix.Jobs.Sources.Jobspin;

public record JobspinOffer
(
    string Guid,
    string Title,
    string Link,
    string? Company,
    string? Location,
    string? ContentHtml,
    DateTimeOffset PubDate,
    string? CompanyLogoUrl
);