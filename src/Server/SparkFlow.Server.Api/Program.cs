// -----------------------------------------------------------------------------
// File: Program.cs
// Path: ./src/Server/SparkFlow.Server.Api/Program.cs
// Summary:
//   Implements the Program component.
//
// Responsibilities:
//   - Provide the implementation for Program
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using SparkFlow.Server.Api.Infrastructure.Authentication;
using SparkFlow.Server.Api.Infrastructure.Correlation;
using SparkFlow.Server.Api.Middlewares;
using SparkFlow.Server.Application;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Infrastructure.Extensions;
using SparkFlow.Server.Infrastructure.Persistence;
using SparkFlow.Shared.Configuration.Extensions;
using SparkFlow.Shared.Logging.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSparkFlowSerilog("SparkFlow.Server.Api");

EnsureDatabaseDirectoryExists(builder.Configuration, builder.Environment.ContentRootPath);

builder.Services.AddSparkFlowSharedFoundation(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICorrelationContextAccessor, HttpCorrelationContextAccessor>();

builder.Services
    .AddAuthentication(AgentAuthenticationDefaults.Scheme)
    .AddScheme<AuthenticationSchemeOptions, AgentBearerAuthenticationHandler>(
        AgentAuthenticationDefaults.Scheme,
        _ => { });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AgentRuntime", policy =>
    {
        policy.AddAuthenticationSchemes(AgentAuthenticationDefaults.Scheme);
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("sparkflow_admin_state", "Active");
        policy.RequireClaim("sparkflow_trust_state", "Trusted");
    });
});

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await AppDbContextBootstrapper.EnsureCreatedAndUpgradedAsync(dbContext);
}

app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();

static void EnsureDatabaseDirectoryExists(IConfiguration configuration, string contentRootPath)
{
    var connectionString = configuration.GetConnectionString("SparkFlowDb");

    if (string.IsNullOrWhiteSpace(connectionString) ||
        !connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
    {
        return;
    }

    var dbPath = connectionString["Data Source=".Length..].Trim();

    if (string.IsNullOrWhiteSpace(dbPath))
    {
        return;
    }

    if (!Path.IsPathRooted(dbPath))
    {
        dbPath = Path.Combine(contentRootPath, dbPath);
    }

    var directory = Path.GetDirectoryName(dbPath);

    if (!string.IsNullOrWhiteSpace(directory))
    {
        Directory.CreateDirectory(directory);
    }
}
