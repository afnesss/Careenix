using System.Net.Http.Json;
using System.Text.Json;
using Careenix.Data.Constants;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.StartupJobsCz;

public class StartupJobsCzClient(HttpClient http, ILogger<StartupJobsCzClient> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };
    public async Task<StartupJobsCzOffer[]> GetFeedAsync(CancellationToken ct)
    {
        var feed = await http.GetFromJsonAsync<StartupJobsCzFeed>(
            VacancySources.StartupJobsCz.FeedPath, JsonOptions, ct)
            ?? throw new InvalidOperationException("StartupJobs.cz returned an empty body");

        return feed.Jobs;
    }
}