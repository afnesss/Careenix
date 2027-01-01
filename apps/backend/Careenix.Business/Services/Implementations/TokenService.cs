using System.Text;
using System.Security.Cryptography;
using Careenix.Data.Entities;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Careenix.Business.Options;
using Careenix.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.WebUtilities;
namespace Careenix.Business.Services;

public class TokenService : ITokenService
{
  private readonly JwtOptions _jwtOptions;
  private readonly CareenixDbContext _dbContext;
  public TokenService(IOptions<JwtOptions> jwtOptions, CareenixDbContext dbContext)
  {
    _jwtOptions = jwtOptions.Value;
    _dbContext = dbContext;
  }

  public string GenerateJWTToken(AppUser user)
  {
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = Encoding.UTF8.GetBytes(_jwtOptions.SecretKey);

    var claims = new List<Claim>
    {
      new(JwtRegisteredClaimNames.Sub, user.Id),
      new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
    };

    var tokenDescription = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(claims),
      Expires = DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes),
      Issuer = _jwtOptions.Issuer,
      Audience = _jwtOptions.Audience,
      SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescription);

    return tokenHandler.WriteToken(token);
  }

  private static readonly TimeSpan ReuseGracePeriod = TimeSpan.FromSeconds(30);

  public async Task<string> GenerateRefreshToken(string userId)
  {
    int refreshTokenValidityDays = _jwtOptions.RefreshTokenDays;
    var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    var hashedToken = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    var refreshToken = new RefreshToken
    {
      ExpiresAtUtc = DateTime.UtcNow.AddDays(refreshTokenValidityDays),
      UserId = userId,
      TokenHash = hashedToken,
    };

    _dbContext.RefreshTokens.Add(refreshToken);
    await _dbContext.SaveChangesAsync();

    await _dbContext.Users
      .Where(user => user.Id == userId)
      .ExecuteUpdateAsync(setters => setters.SetProperty(user => user.LastActiveAt, DateTime.UtcNow));

    return rawToken;
  }

  public async Task<RefreshToken?> ValidateRefreshToken(string rawToken)
  {
    var hashedToken = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    var token = await _dbContext.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hashedToken);

    if (token is null)
    {
      return null;
    }

    if (token.RevokedAtUtc is not null && token.RevokedAtUtc < DateTime.UtcNow - ReuseGracePeriod)
    {
      await RevokeAllActiveRefreshTokens(token.UserId);
      return null;
    }

    if (token.ExpiresAtUtc < DateTime.UtcNow)
    {
      return null;
    }

    return token;
  }

  public async Task RevokeRefreshToken(RefreshToken token)
  {
    token.RevokedAtUtc ??= DateTime.UtcNow;
    await _dbContext.SaveChangesAsync();
  }

  public async Task RevokeAllActiveRefreshTokens(string userId)
  {
    var now = DateTime.UtcNow;

    await _dbContext.RefreshTokens
      .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
      .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.RevokedAtUtc, now));
  }

  public string CreateUrl(string token, string url, string userId)
  {
    var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

    var confirmationUrl = QueryHelpers.AddQueryString(
      url,
      new Dictionary<string, string?>
      {
        ["userId"] = userId,
        ["code"] = encodedToken
      });

    return confirmationUrl;
  }
}
