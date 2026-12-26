using Careenix.Data.Constants;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinClient(HttpClient http)
{
  public async Task<string> GetFeedAsync(CancellationToken ct)
  {
    return await http.GetStringAsync(VacancySources.Jobspin.FeedPath, ct);
  }
}