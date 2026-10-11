namespace Careenix.Jobs.Sources.StartupJobsCz;

public record StartupJobsCzFeed(
    StartupJobsCzOffer[] Jobs
);

public record StartupJobsCzOffer(
    string Id,
    string Title,
    string Url,
    string? DescriptionHtml,
    StartupJobsCzSalary? Salary,
    StartupJobsCzCompany? Company,
    string? City,
    string[]? Cities,
    DateTimeOffset PublishedAt,
    DateTimeOffset? UpdatedAt);

public record StartupJobsCzCompany(
    string Name,
    string? LogoUrl
);

public record StartupJobsCzSalary(
    string? Text,
    decimal? Min,
    decimal? Max,
    string? Currency,
    string? Unit
);
