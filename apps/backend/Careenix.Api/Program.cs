using Careenix.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Careenix.Business.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.Extensions.Options;
using System.Text;
using Careenix.Api.Configuration;
using Careenix.Api.ErrorHandling;
using Careenix.Business.Interfaces;
using Careenix.Business.Options;
using Microsoft.AspNetCore.Authentication.Google;
using Careenix.Jobs.Configuration;
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Common;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CareenixDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));


var clientUrl = builder.Configuration["ClientUrl"]
    ?? throw new InvalidOperationException("ClientUrl is not configured.");

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(clientUrl).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));


builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = true;
});

builder.Services
    .AddOptions<GoogleAuthOptions>()
    .Bind(builder.Configuration.GetSection(GoogleAuthOptions.SectionName))
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ClientId),
        "GoogleAuth:ClientId is required.")
    .Validate(
        options => !string.IsNullOrWhiteSpace(options.ClientSecret),
        "GoogleAuth:ClientSecret is required.")
    .ValidateOnStart();

builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<BrevoApiOptions>()
    .Bind(builder.Configuration.GetSection(BrevoApiOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer()
    .AddCookie("GoogleExternal", options =>
    {
        options.Cookie.Name = "careenix_google_external";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddGoogle(GoogleDefaults.AuthenticationScheme, options =>
    {
        options.ClientId =
            builder.Configuration["GoogleAuth:ClientId"]!;

        options.ClientSecret =
            builder.Configuration["GoogleAuth:ClientSecret"]!;

        options.SignInScheme = "GoogleExternal";
        options.CallbackPath = "/auth/google/callback";
    });

builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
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

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAuthorization();
builder.Services.AddCareenixIdentity();
builder.Services.AddCareenixJobs(builder.Configuration);
builder.Services.AddControllers();

builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddHttpClient<IEmailService, BrevoEmailService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/api/docs");

    app.MapPost("/api/admin/parse-description", async (HttpRequest request, DescriptionParser parser) =>
    {
        using var reader = new StreamReader(request.Body);
        return parser.Parse(await reader.ReadToEndAsync());
    });

    app.MapPost("/api/admin/jobspin-count", async (JobspinClient c, JobspinReader r, CancellationToken ct) =>
    {
        var xml = await c.GetFeedAsync(ct);
        return r.ReadJobspinOffers(xml);
    });

    app.MapGet("/api/admin/jobspin-preview", async (
    JobspinClient client,
    JobspinReader reader,
    JobspinMapper mapper,
    CancellationToken ct) =>
    {
        var offers = reader.ReadJobspinOffers(await client.GetFeedAsync(ct));
        return offers.Take(3).Select(mapper.Map);
    });

    app.MapPost("/api/admin/scrape/{key}", async (
    string key,
    IEnumerable<IVacancyScraper> scrapers,
    CancellationToken ct) =>
    {
        var scraper = scrapers.FirstOrDefault(s => s.SourceKey == key);
        return scraper is null ? Results.NotFound() : Results.Ok(await scraper.RunAsync(ct));
    });
}
else
{
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
