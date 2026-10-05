using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Configuration;
using Careenix.Jobs.Enrichment.Services;
using Careenix.Jobs.Host.Jobs;
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Jobspin;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CareenixDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHangfireServer();

builder.Services.AddCareenixJobs(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapPost("/api/admin/parse-description", async (HttpRequest request, DescriptionParser parser) =>
    {
        using var reader = new StreamReader(request.Body);
        return parser.Parse(await reader.ReadToEndAsync());
    });

    app.MapPost("/api/admin/jobspin-count", async (JobspinClient c, JobspinReader r, CancellationToken ct) =>
    {
        var xml = await c.GetFeedAsync(ct);
        return r.ReadJobspinOffers(xml);
    });

    app.MapGet("/api/admin/jobspin-preview", async (
    JobspinClient client,
    JobspinReader reader,
    JobspinMapper mapper,
    CancellationToken ct) =>
    {
        var offers = reader.ReadJobspinOffers(await client.GetFeedAsync(ct));
        return offers.Take(3).Select(mapper.Map);
    });

    app.MapGet("/api/admin/cooljobs-preview", async (
    CoolJobsClient client,
    CoolJobsReader reader,
    CancellationToken ct) =>
    {
        var html = await client.GetFirstPageAsync(ct);
        return reader.ReadOffers(html);
    });

    app.MapPost("/api/admin/scrape/{key}", async (
    string key,
    IEnumerable<IVacancyScraper> scrapers,
    CancellationToken ct) =>
    {
        var scraper = scrapers.FirstOrDefault(s => s.SourceKey == key);
        return scraper is null ? Results.NotFound() : Results.Ok(await scraper.RunAsync(ct));
    });

    app.MapPost("/api/admin/ai-test", async (
    ChatClient client,
    CancellationToken ct) =>
    {
        var completion = await client.CompleteChatAsync(
            [new UserChatMessage("Response with the message that tell me you model, and your strength and weeknesses")],
            cancellationToken: ct);

        return completion.Value.Content[0].Text;
    });

    app.MapPost("/api/admin/ai-test-desc", async (
    ChatClient client,
    CareenixDbContext db,
    CancellationToken ct) =>
    {
        var vacancy = await db.Vacancies.FirstAsync(v => v.SourceKey == "mpsv" && v.DescriptionText.Length > 100, ct);

        var completion = await client.CompleteChatAsync(
            [new UserChatMessage($"Extract the technologies mentioned in this job description, comma-separated: {vacancy.DescriptionText}, if there is no technologies, write skills that are needed, in neither, write Answer: none")],
            cancellationToken: ct);

        return $"Text: [{completion.Value.Content[0].Text}] | Refusal: [{completion.Value.Content[0].Refusal}] | FinishReason:{completion.Value.FinishReason} | ContentParts: {completion.Value.Content.Count}";
    });

    app.MapPost("/api/admin/ai-test-enrichment", async (
    ChatClient client,
    IVacancyEnrichService enrichService,
    CareenixDbContext db,
    CancellationToken ct) =>
    {
        string[] keys = ["jobspin", "mpsv", "cooljobs", "himalayas", "startup-jobs"];

        var response = "";

        foreach (var key in keys)
        {
            var vacancy = await db.Vacancies.FirstAsync(v => v.SourceKey == key && v.DescriptionText.Length > 100, ct);

            await enrichService.EnrichAsync(vacancy, ct);

            response += $"\n{key}: education={vacancy.Education}, " +
                $"seniority=[{string.Join(",", vacancy.Seniority)}], " +
                $"remote=[{string.Join(",", vacancy.RemoteType)}], " +
                $"employment=[{string.Join(",", vacancy.EmploymentType)}], " +
                $"salary={vacancy.SalaryMin}-{vacancy.SalaryMax} {vacancy.Currency}/{vacancy.SalaryUnit}, " +
                $"language=[{string.Join(",", vacancy.Language.Select(l => $"{l.Language}:{l.Level}"))}]" +
                $"technologies=[{string.Join(",", vacancy.Technologies)}]" +
                $"industries=[{string.Join(",", vacancy.IndustryGroup)}]";
        }

        await db.SaveChangesAsync(ct);

        return response;
    });
}

using var scope = app.Services.CreateScope();
var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
string[] sources =
{
      VacancySources.Mpsv.Key,
      VacancySources.Jobspin.Key,
      VacancySources.StartupJobs.Key,
      VacancySources.CoolJobs.Key,
      VacancySources.Himalayas.Key,
};

foreach (var source in sources)
{
    recurringJobManager.AddOrUpdate<ScrapeRunner>(
    source,
    runner => runner.RunAsync(source, CancellationToken.None),
    Cron.Daily());
}

app.MapGet("/", () => "Hello World!");
app.UseHangfireDashboard();

app.Run();
