using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Careenix.Data.Constants;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.Himalayas;

public class HimalayasClient(HttpClient http, ILogger<HimalayasClient> logger)
{
    private static readonly TimeSpan MinInterval = TimeSpan.FromSeconds(1.5);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async IAsyncEnumerable<HimalayasOffer[]> GetFeedAsync([EnumeratorCancellation] CancellationToken ct, string? Country = null)
    {
        var page = 1;
        bool hasMore = true;

        while (hasMore)
        {
            var query = new List<string> { $"page={page}" };

            if (!string.IsNullOrWhiteSpace(Country))
            {
                query.Add($"country={Uri.EscapeDataString(Country)}");
            }

            var apiUrl = $"{VacancySources.Himalayas.ApiUrl}?{string.Join('&', query)}";

            var response = await http.GetFromJsonAsync<HimalayasResponse>(apiUrl, JsonOptions, ct)
                ?? throw new InvalidOperationException($"Himalayas returned an empty body for {apiUrl}");

            logger.LogInformation(
                "Himalayas: page={Page} offers={Count}",
                page, response.Jobs.Length);

            hasMore = response.Jobs.Length > 0;
            page++;

            yield return response.Jobs;

            if (hasMore)
            {
                await Task.Delay(MinInterval, ct);
            }
        }
    }
}
