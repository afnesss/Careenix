using Careenix.Business.Authentication.Models;
using Microsoft.AspNetCore.Identity;

namespace Careenix.Business.Authentication.Interfaces;

public interface IAuthService
{
  Task<IdentityResult> RegisterAsync(string email, string password, string? displayName);
  Task<LoginResult> LoginAsync(string email, string password);
}
