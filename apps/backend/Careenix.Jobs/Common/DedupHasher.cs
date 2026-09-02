using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Careenix.Jobs.Common;

internal static class DedupHasher
{
  public static string Build(string? company, string? title, string? city)
  {
    var input = $"{Normalize(company)}|{Normalize(title)}|{Normalize(city)}";
    var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
    return Convert.ToHexString(bytes).ToLowerInvariant();
  }
  public static string Normalize(string? value)
  {
    if (string.IsNullOrWhiteSpace(value))
    {
      return string.Empty;
    }

    var chars = value.ToLowerInvariant()
        .Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

    return string.Join(' ', new string(chars.ToArray())
    .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
  }
}