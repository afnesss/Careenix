using Careenix.Data;
using Careenix.Data.Constants;
using Careenix.Jobs.Configuration;
using Careenix.Jobs.Enrichment;
using Careenix.Jobs.Host;
using Careenix.Jobs.Host.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<CareenixDbContext>(opt =>
    opt.UseNpgsql(
        builder.Configuration.GetConnectionString("Default"),
        npsgl => npsgl.UseVector()));

builder.Services.AddSingleton<EnrichmentFieldCatalog>();

builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(builder.Configuration.GetConnectionString("Default"),
    new PostgreSqlStorageOptions { DistributedLockTimeout = TimeSpan.FromMinutes(20) }));

builder.Services.AddHangfireServer(options => options.ServerName = "careenix-hangfire");

builder.Services.AddCareenixJobs(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapTestEndpoints();
}

using var scope = app.Services.CreateScope();
var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

var db = scope.ServiceProvider.GetRequiredService<CareenixDbContext>();
var catalog = scope.ServiceProvider.GetRequiredService<EnrichmentFieldCatalog>();

catalog.Load(await db.EnrichmentFields.AsNoTracking().ToListAsync());

foreach (var module in scope.ServiceProvider.GetServices<IEnrichmentFieldModule>())
    catalog.Get(module.Name); // if some field module is not registered it will throw an error now

string[] sources =
{
      VacancySources.Mpsv.Key,
      VacancySources.Jobspin.Key,
      VacancySources.StartupJobs.Key,
      VacancySources.CoolJobs.Key,
      VacancySources.Himalayas.Key,
      VacancySources.StartupJobsCz.Key,
};

foreach (var source in sources)
{
    recurringJobManager.AddOrUpdate<ScrapeRunner>(
    source,
    runner => runner.RunAsync(source, CancellationToken.None),
    Cron.Daily());
}

recurringJobManager.AddOrUpdate<EnrichRunner>("enrich", runner => runner.RunAsync(CancellationToken.None), Cron.MinuteInterval(15));
recurringJobManager.AddOrUpdate<EmbeddingRunner>("embedding", runner => runner.RunAsync(CancellationToken.None), Cron.MinuteInterval(15));
recurringJobManager.AddOrUpdate<InactiveUsersCleanupRunner>("inactive-users-cleanup", runner => runner.RunAsync(CancellationToken.None), Cron.Daily());

app.MapGet("/", () => "Hello World!");
app.UseHangfireDashboard();

app.Run();
