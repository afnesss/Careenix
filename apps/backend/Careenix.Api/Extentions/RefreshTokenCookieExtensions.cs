using Careenix.Api.Constants;

namespace Careenix.Api.Extentions;

public static class RefreshTokenCookieExtensions
{
  public static void AppendRefreshTokenCookie(this HttpResponse response, string refreshToken, int refreshTokenDays)
  {
    response.Cookies.Append(AuthConstants.RefreshToken, refreshToken, new CookieOptions
    {
      HttpOnly = true,
      Secure = true,
      SameSite = SameSiteMode.Strict,
      Expires = DateTimeOffset.UtcNow.AddDays(refreshTokenDays),
      Path = "/"
    });
  }

  public static void DeleteRefreshTokenCookie(this HttpResponse response)
  {
    response.Cookies.Delete(AuthConstants.RefreshToken);
  }
}
