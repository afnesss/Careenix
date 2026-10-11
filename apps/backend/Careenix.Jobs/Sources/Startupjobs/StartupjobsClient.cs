using Careenix.Data.Constants;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Startupjobs;

public class StartupjobsClient(HttpClient http, ILogger<StartupjobsClient> logger)
{
  private static readonly TimeSpan MinInterval = TimeSpan.FromSeconds(3.2);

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

      if (countryCode is not null && countryCode.Length == 2)
      {
        apiUrl = apiUrl.Contains("?") ? apiUrl + "&" : apiUrl + "?";
        apiUrl += $"country={countryCode}";
      }
      if (nextCursor.HasValue)
      {
        apiUrl = apiUrl.Contains("?") ? apiUrl + "&" : apiUrl + "?";
        apiUrl += $"starting_after={nextCursor.Value}";
      }

      var response = await http.GetFromJsonAsync<StartupjobsResponse>(apiUrl, JsonOptions, ct)
          ?? throw new InvalidOperationException(
              $"Startup.jobs returned an empty body for {apiUrl}");

      offers.AddRange(response.Data);

      logger.LogInformation(
          "{Country}: page {Count} offers, total={Total}, hasMore={HasMore}, cursor={Cursor}",
          countryCode ?? "all", response.Data.Length, response.TotalCount,
          response.HasMore, response.NextCursor);

      hasMore = response.HasMore && response.NextCursor.HasValue;
      nextCursor = response.NextCursor;

      if (hasMore)
        await Task.Delay(MinInterval, ct);
    }

    logger.LogInformation("{Country}: finished, {Total} offers collected",
        countryCode ?? "all", offers.Count);

    return offers.ToArray();
  }
}