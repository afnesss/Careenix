using Careenix.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Careenix.Api.Configuration;
using Careenix.Api.Extentions;
using Careenix.Business.Options;
using Careenix.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CareenixDbContext>(opt =>
    opt.UseNpgsql(
        builder.Configuration.GetConnectionString("Default"),
        npsgl => npsgl.UseVector()));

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
builder.Services.AddCareenixOpenAi(builder.Configuration);
builder.Services.AddCareenixAuthServices();
builder.Services.AddCareenixPreferencesServices();
builder.Services.AddCareenixCvServices();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/api/docs");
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
