using System.Security.Cryptography;
using System.Text;
using Careenix.Data.Common;

namespace Careenix.Jobs.Common;

internal static class DedupHasher
{
  public static string Build(string? company, string? title, string? city)
  {
    var input = $"{TextNormalizer.Normalize(company)}|{TextNormalizer.Normalize(title)}|{TextNormalizer.Normalize(city)}";
    var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
    return Convert.ToHexString(bytes).ToLowerInvariant();
  }
}
