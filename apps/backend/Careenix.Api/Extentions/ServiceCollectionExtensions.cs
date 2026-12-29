using System.Text;
using Careenix.Api.Constants;
using Careenix.Api.Services;
using Careenix.Business.Options;
using Careenix.Business.Services;
using Careenix.Business.Services.Ai;
using Careenix.Business.Services.Implementations;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using OpenAI.Chat;
using OpenAI.Embeddings;

namespace Careenix.Api.Extentions;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddCareenixClientOptions(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<ClientOptions>()
        .Bind(configuration.GetSection(ClientOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    return services;
  }

  public static IServiceCollection AddCareenixJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<JwtOptions>()
        .Bind(configuration.GetSection(JwtOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    services
        .AddAuthentication(options =>
        {
          options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
          options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer();

    services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
        .Configure<IOptions<JwtOptions>>((options, jwt) =>
        {
          var jwtOptions = jwt.Value;

          options.MapInboundClaims = false;

          options.TokenValidationParameters = new TokenValidationParameters
          {
            NameClaimType = JwtRegisteredClaimNames.Sub,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
          };
        });

    return services;
  }

  public static IServiceCollection AddCareenixGoogleAuthentication(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<GoogleAuthOptions>()
        .Bind(configuration.GetSection(GoogleAuthOptions.SectionName))
        .Validate(
            options => !string.IsNullOrWhiteSpace(options.ClientId),
            "GoogleAuth:ClientId is required.")
        .Validate(
            options => !string.IsNullOrWhiteSpace(options.ClientSecret),
            "GoogleAuth:ClientSecret is required.")
        .ValidateOnStart();

    services
        .AddAuthentication()
        .AddCookie(AuthConstants.GoogleExternal, options =>
        {
          options.Cookie.Name = "careenix_google_external";
          options.Cookie.HttpOnly = true;
          options.Cookie.SameSite = SameSiteMode.Lax;
          options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
          options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
        })
        .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
        {
          options.SignInScheme = AuthConstants.GoogleExternal;
          options.CallbackPath = "/auth/google/callback";
        });

    services.AddOptions<GoogleOptions>(GoogleDefaults.AuthenticationScheme)
        .Configure<IOptions<GoogleAuthOptions>>((options, google) =>
        {
          options.ClientId = google.Value.ClientId;
          options.ClientSecret = google.Value.ClientSecret;
        });

    return services;
  }

  public static IServiceCollection AddCareenixBrevo(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<BrevoApiOptions>()
        .Bind(configuration.GetSection(BrevoApiOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    services.AddHttpClient<IEmailSenderService, EmailSenderService>();
    services.AddScoped<IEmailHelperService, EmailHelperService>();

    return services;
  }

  public static IServiceCollection AddCareenixOpenAi(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddOptions<OpenAiOptions>()
        .Bind(configuration.GetSection(OpenAiOptions.SectionName))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    services.AddSingleton(serviceProvider =>
    {
      var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;
      return new EmbeddingClient(options.EmbeddingModel, options.ApiKey);
    });

    services.AddSingleton(serviceProvider =>
    {
      var options = serviceProvider.GetRequiredService<IOptions<OpenAiOptions>>().Value;
      return new ChatClient(options.CvParseModel, options.ApiKey);
    });

    return services;
  }

  public static IServiceCollection AddCareenixAuthServices(this IServiceCollection services)
  {
    services.AddHttpContextAccessor();
    services.AddScoped<ICurrentUser, CurrentUser>();
    services.AddScoped<ITokenService, TokenService>();
    services.AddScoped<IAccountAccessService, AccountAccessService>();
    services.AddScoped<IAuthService, AuthService>();
    services.AddScoped<IGoogleAuthService, GoogleAuthService>();

    return services;
  }

  public static IServiceCollection AddCareenixPreferencesServices(this IServiceCollection services)
  {
    services.AddScoped<IUserPreferencesService, UserPreferencesService>();
    services.AddScoped<IVacancyService, VacancyService>();
    services.AddScoped<IFilterOptionsService, FilterOptionsService>();

    return services;
  }

  public static IServiceCollection AddCareenixCvServices(this IServiceCollection services)
  {
    services.AddScoped<ICvService, CvService>();
    services.AddScoped<ICvTextExtractor, CvTextExtractor>();
    services.AddScoped<ICvParser, CvParser>();
    services.AddScoped<AiJsonClient>();
    services.AddScoped<IVacancyAnalyzer, VacancyAnalyzer>();
    services.AddScoped<IVacancyAnalysisService, VacancyAnalysisService>();
    services.AddScoped<ICvSuggester, CvSuggester>();
    services.AddScoped<ICvSuggestionService, CvSuggestionService>();

    return services;
  }
}
