using System.Net.Http.Json;
using Careenix.Data.Constants;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsClient(HttpClient http)
{
  public async Task<string> GetPageAsync(string url, CancellationToken ct)
  {
    return await http.GetStringAsync(url, ct);
  }

  public Task<string> GetFirstPageAsync(CancellationToken ct)
  {
    return GetPageAsync(VacancySources.CoolJobs.ApiUrl, ct);
  }

  public async Task<CoolJobsPage> GetNextPageAsync(string cursor, CancellationToken ct)
  {
    var form = new FormUrlEncodedContent(new Dictionary<string, string>
    {
      ["action"] = "FeedNext",
      ["nextdata"] = cursor,
    });

    var response = await http.PostAsync(VacancySources.CoolJobs.ApiUrl, form, ct);
    response.EnsureSuccessStatusCode();

    var isJson = response.Content.Headers.ContentType?.MediaType == "application/json";

    if (isJson)
    {
      return await response.Content.ReadFromJsonAsync<CoolJobsPage>(ct)
         ?? throw new InvalidOperationException("CoolJobs returned an empty JSON body");
    }

    var html = await response.Content.ReadAsStringAsync(ct);
    return new CoolJobsPage(html, NextData: null);

  }
}