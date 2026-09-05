using System.Security.Claims;
using Careenix.Business.Models;

namespace Careenix.Business.Interfaces;

public interface IGoogleAuthService
{
  Task<GoogleLoginResult> LoginWithGoogleAsync(ClaimsPrincipal principal);
}
