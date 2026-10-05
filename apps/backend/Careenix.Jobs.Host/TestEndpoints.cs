using Careenix.Data;
using Careenix.Jobs.Enrichment.Services;
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Sources.Jobspin;
using Microsoft.EntityFrameworkCore;
using OpenAI.Chat;

namespace Careenix.Jobs.Host;

public static class TestEndpoints
{
    public static void MapTestEndpoints(this WebApplication app)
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
                var vacancies = await db.Vacancies
                    .Where(v => v.SourceKey == key && v.DescriptionText.Length > 100 && v.EnrichedAt == null)
                    .OrderBy(v => v.Id)
                    .Skip(5)
                    .Take(3)
                    .ToListAsync(ct);

                if (vacancies.Count == 0)
                {
                    response += $"\n{key}: no vacancy found";
                    continue;
                }

                foreach (var vacancy in vacancies)
                {
                    await enrichService.EnrichAsync(vacancy, ct);

                    response += $"\n{key} [{vacancy.Id}]: education={vacancy.Education}, " +
                        $"seniority=[{string.Join(",", vacancy.Seniority)}], " +
                        $"remote=[{string.Join(",", vacancy.RemoteType)}], " +
                        $"employment=[{string.Join(",", vacancy.EmploymentType)}], " +
                        $"salary={vacancy.SalaryMin}-{vacancy.SalaryMax} {vacancy.Currency}/{vacancy.SalaryUnit}, " +
                        $"language=[{string.Join(",", vacancy.Language.Select(l => $"{l.Language}:{l.Level}"))}], " +
                        $"technologies=[{string.Join(",", vacancy.Technologies)}], " +
                        $"industries=[{string.Join(",", vacancy.IndustryGroup)}], " +
                        $"city=[{string.Join(",", vacancy.City)}], " +
                        $"country=[{string.Join(",", vacancy.CountryCode)}]";
                }
            }

            await db.SaveChangesAsync(ct);

            return response;
        });
    }
}
