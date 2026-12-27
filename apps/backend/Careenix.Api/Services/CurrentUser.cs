using System.Security.Claims;
using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using Careenix.Business.Services;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Careenix.Api.Services;

public class CurrentUser : ICurrentUser
{
  private readonly IHttpContextAccessor _httpContextAccessor;

  public CurrentUser(IHttpContextAccessor httpContextAccessor)
  {
    _httpContextAccessor = httpContextAccessor;
  }

  public string UserId => _httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
    ?? throw new UnauthorizedException(ErrorCodes.Auth.InvalidToken);
}
