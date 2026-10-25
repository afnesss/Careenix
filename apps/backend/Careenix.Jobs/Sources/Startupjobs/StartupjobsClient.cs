using Careenix.Data.Constants;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsClient(HttpClient http, ILogger<StartupjobsClient> logger)
{
  private static readonly TimeSpan MinInterval = TimeSpan.FromSeconds(3.2);
  private const int PageLimit = 50;//max page limit for startup jobs, default - 20

  private static readonly SemaphoreSlim Throttle = new(1, 1); // first 1 - number of start keys, second 1 - max number of keys at a time
  private static DateTime nextRequestAt = DateTime.MinValue;

  private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
  {
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
  };
  public Task<StartupjobsOffer[]> GetCompanyJobsAsync(string slug, CancellationToken ct) =>
    GetFeedAsync(VacancySources.StartupJobs.CompanyJobsUrl(slug), null, ct);

  public async Task<StartupjobsOffer[]> GetFeedAsync(string apiUrl, string? countryCode, CancellationToken ct)
  {
    var offers = new List<StartupjobsOffer>();
    bool hasMore = true;
    int? nextCursor = null;

    while (hasMore)
    {
      List<string> query = [$"limit={PageLimit}"];

      if (countryCode is not null && countryCode.Length == 2)
      {
        query.Add($"country={countryCode}");
      }
      if (nextCursor.HasValue)
      {
        query.Add($"starting_after={nextCursor.Value}");
      }

      string url = $"{apiUrl}?{string.Join('&', query)}";

      await WaitForSlotAsync(ct);

      var response = await http.GetFromJsonAsync<StartupjobsResponse>(url, JsonOptions, ct)
          ?? throw new InvalidOperationException(
              $"Startup.jobs returned an empty body for {url}");

      offers.AddRange(response.Data);

      logger.LogInformation(
          "{Country}: page {Count} offers, total={Total}, hasMore={HasMore}, cursor={Cursor}",
          countryCode ?? "all", response.Data.Length, response.TotalCount,
          response.HasMore, response.NextCursor);

      hasMore = response.HasMore && response.NextCursor.HasValue;
      nextCursor = response.NextCursor;
    }

    logger.LogInformation("{Country}: finished, {Total} offers collected",
        countryCode ?? "all", offers.Count);

    return offers.ToArray();
  }

  //if verify runner and normal runner run at the same time, keep mininterval between every request to respect rate limit
  private static async Task WaitForSlotAsync(CancellationToken ct)
  {
    await Throttle.WaitAsync(ct);
    try
    {
      TimeSpan wait = nextRequestAt - DateTime.UtcNow;
      if (wait > TimeSpan.Zero)
        await Task.Delay(wait, ct);

      nextRequestAt = DateTime.UtcNow + MinInterval;
    }
    finally
    {
      Throttle.Release();
    }
  }
}