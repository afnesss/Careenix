using Careenix.Data.Entities;

namespace Careenix.Business.Interfaces;

public interface ITokenService
{
  string GenerateJWTToken(AppUser user);
  Task<string> GenerateRefreshToken(string userId);
  Task<RefreshToken?> ValidateRefreshToken(string rawToken);
  Task RevokeRefreshToken(RefreshToken token);
  Task RevokeAllActiveRefreshTokens(string userId);
  string CreateUrl(string token, string url, string userId);
}
