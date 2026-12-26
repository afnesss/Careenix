using Careenix.Data;
using Careenix.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace Careenix.Api.Configuration;

public static class IdentityConfiguration
{
  public static IServiceCollection AddCareenixIdentity(this IServiceCollection services)
  {
    services
        .AddIdentityCore<AppUser>(options =>
        {
          options.User.RequireUniqueEmail = true;
          options.SignIn.RequireConfirmedEmail = true;

          options.Password.RequiredLength = 8;
          options.Password.RequireUppercase = true;
          options.Password.RequireLowercase = true;
          options.Password.RequireNonAlphanumeric = false;
          options.Password.RequiredUniqueChars = 1;

          options.Lockout.AllowedForNewUsers = false;

        })
        .AddEntityFrameworkStores<CareenixDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

    return services;
  }
}