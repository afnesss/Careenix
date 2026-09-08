using Careenix.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Careenix.Api.Configuration;
using Careenix.Api.Extentions;
using Careenix.Business.Options;
using Careenix.Jobs.Configuration;
using Careenix.Jobs.Html;
using Careenix.Jobs.Sources.Jobspin;
using Careenix.Jobs.Sources.CoolJobs;
using Careenix.Jobs.Common;
using Careenix.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CareenixDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var clientUrl = builder.Configuration[$"{ClientOptions.SectionName}:{nameof(ClientOptions.Url)}"]
    ?? throw new InvalidOperationException("Client:Url is not configured.");

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(clientUrl).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

builder.Services.Configure<IdentityOptions>(options =>
{
    options.User.RequireUniqueEmail = true;
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddAuthorization();
builder.Services.AddCareenixClientOptions(builder.Configuration);
builder.Services.AddCareenixIdentity();
builder.Services.AddCareenixJwtAuthentication(builder.Configuration);
builder.Services.AddCareenixGoogleAuthentication(builder.Configuration);
builder.Services.AddCareenixBrevo(builder.Configuration);
builder.Services.AddCareenixJobs(builder.Configuration);
builder.Services.AddCareenixAuthServices();
builder.Services.AddControllers();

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

    app.MapGet("/api/admin/cooljobs-preview", async (
    CoolJobsClient client,
    CoolJobsReader reader,
    CancellationToken ct) =>
    {
        var html = await client.GetFirstPageAsync(ct);
        return reader.ReadOffers(html);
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
