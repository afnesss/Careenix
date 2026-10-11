namespace Careenix.Data.Constants;

public static class VacancySources
{
    public const int SaveBatchSize = 50;

    public static class Jobspin
    {
        public const string Key = "jobspin";
        public const string Name = "Jobspin.cz";
        public const string BaseUrl = "https://www.jobspin.cz";
        public const string FeedPath = "/?feed=job_feed&posts_per_page=1000";
        public const string LogoUrl = "/sources/jobspin.png";
    }

    public static class StartupJobs
    {
        public const string Key = "startup-jobs";
        public const string Name = "Startup.Jobs";
        public const string BaseUrl = "https://startup.jobs";
        public const string ApiBaseUrl = "https://api.startup.jobs";
        public const string ApiUrl = ApiBaseUrl + "/v1/jobs";
        public static string CompanyJobsUrl(string slug) =>
            $"{ApiBaseUrl}/v1/companies/{Uri.EscapeDataString(slug)}/jobs";
        public const string LogoUrl = "/sources/startup-jobs.svg";
        public static readonly HashSet<string> AllowedCountries =
            new(["cz", "sk", "de", "pl", "at"], StringComparer.OrdinalIgnoreCase); //it has OrdinalIgnoreCase and is fater in getting a code
    }

    public static class CoolJobs
    {
        public const string Key = "cooljobs";
        public const string Name = "CoolJobs";
        public const string BaseUrl = "https://www.cooljobs.eu/cz/";
        public const string ApiUrl = "hledat-pozici/1096.html";
        public const string LogoUrl = "/sources/cooljobs.svg";
    }

    public static class Himalayas
    {
        public const string Key = "himalayas";
        public const string Name = "Himalayas";
        public const string BaseUrl = "https://himalayas.app";
        public const string ApiUrl = "/jobs/api/search";
        public const string LogoUrl = "/sources/himalayas.svg";
    }

    public static class Mpsv
    {
        public const string Key = "mpsv";
        public const string Name = "MPSV";
        public const string BaseUrl = "https://data.mpsv.cz";
        public const string JsonUrl = "/od/soubory/volna-mista/volna-mista.json";
        public const string LogoUrl = "/sources/mpsv.png";

    }
}