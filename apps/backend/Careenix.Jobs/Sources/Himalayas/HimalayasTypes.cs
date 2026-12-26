namespace Careenix.Jobs.Sources.Himalayas;

public record HimalayasResponse(
    long UpdatedAt,
    int TotalCount,
    int Limit,
    string? NextCursor,
    HimalayasOffer[] Jobs
);

public record HimalayasOffer(
    string Guid,
    string Title,
    string? CompanyName,
    string? CompanySlug,
    string? CompanyLogo,
    string? EmploymentType,
    decimal? MinSalary,
    decimal? MaxSalary,
    string? Currency,
    string? SalaryPeriod,
    string[] Seniority,
    string[] Categories,
    string[] ParentCategories,
    string? Description,
    long PubDate,
    long? ExpiryDate,
    string[] LocationRestrictions,
    double[] TimezoneRestrictions
);
