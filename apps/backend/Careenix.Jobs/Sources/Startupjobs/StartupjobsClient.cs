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
  public async Task<StartupjobsOffer[]> GetFeedAsync(CancellationToken ct, string? CountryCode)
  {
    var offers = new List<StartupjobsOffer>();
    bool hasMore = true;
    int? nextCursor = null;

    while (hasMore)
    {
      var apiUrl = VacancySources.StartupJobs.ApiUrl;

      if (CountryCode is not null && CountryCode.Length == 2)
      {
        apiUrl = apiUrl.Contains("?") ? apiUrl + "&" : apiUrl + "?";
        apiUrl += $"country={CountryCode}";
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
          CountryCode ?? "all", response.Data.Length, response.TotalCount,
          response.HasMore, response.NextCursor);

      hasMore = response.HasMore && response.NextCursor.HasValue;
      nextCursor = response.NextCursor;

      if (hasMore)
        await Task.Delay(MinInterval, ct);
    }

    logger.LogInformation("{Country}: finished, {Total} offers collected",
        CountryCode ?? "all", offers.Count);

    return offers.ToArray();
  }
}