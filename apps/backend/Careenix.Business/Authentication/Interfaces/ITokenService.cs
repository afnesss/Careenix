using Careenix.Data.Entities;

namespace Careenix.Business.Authentication.Interfaces;

public interface ITokenService
{
  string GenerateJWTToken(AppUser user);
  Task<string> GenerateRefreshToken(string userId);
  Task<RefreshToken?> ValidateRefreshToken(string rawToken);
  Task RevokeRefreshToken(RefreshToken token);
  Task RevokeAllActiveRefreshTokens(string userId);
}
