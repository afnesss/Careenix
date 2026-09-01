using System.Net.Http.Json;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsClient(HttpClient http)
{
  public async Task<string> GetFirstPageAsync(CancellationToken ct)
  {
    return await http.GetStringAsync(CoolJobsConstants.FeedPath, ct);
  }

  public async Task<CoolJobsPage> GetNextPageAsync(string cursor, CancellationToken ct)
  {
    var form = new FormUrlEncodedContent(new Dictionary<string, string>
    {
      ["action"] = "FeedNext",
      ["nextdata"] = cursor,
    });

    var response = await http.PostAsync(CoolJobsConstants.FeedPath, form, ct);
    response.EnsureSuccessStatusCode();

    return await response.Content.ReadFromJsonAsync<CoolJobsPage>(ct)
       ?? throw new InvalidOperationException("CoolJobs returned an empty body");

  }
}