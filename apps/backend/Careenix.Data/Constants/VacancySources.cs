namespace Careenix.Data.Constants;

public static class VacancySources
{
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
        public const string ApiUrl = "https://api.startup.jobs/v1/jobs";
        public const string LogoUrl = "/sources/startup-jobs.svg";
    }
}