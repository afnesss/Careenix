using System.Text;
using Careenix.Data.Entities;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Careenix.Business.Authentication.Models;

namespace Careenix.Business.Authentication;

public class TokenService
{
  private readonly JwtOptions _jwtOptions;
  public TokenService(IOptions<JwtOptions> jwtOptions)
  {
    _jwtOptions = jwtOptions.Value;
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

  // public async Task<string> GenerateRefreshTokenI(int userId)
  // {
  //   int refreshTokenValidityDays = _jwtOptions.RefreshTokenDays;

  //   var refreshToken = new RefreshToken
  //   {
  //     Id = Guid.NewGuid(),
  //     ExpiresAtUtc = DateTime.UtcNow.AddDays(refreshTokenValidityDays),
  //     UserId = userId.ToString(),
  //     TokenHash
  //   }
  // }
}
