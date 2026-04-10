// -----------------------------------------------------------------------------
// File: SparkFlowWebApplicationFactory.cs
// Path: ./tests/SparkFlow.IntegrationTests/SparkFlowWebApplicationFactory.cs
// Summary:
//   Implements the SparkFlowWebApplicationFactory component.
//
// Responsibilities:
//   - Provide the implementation for SparkFlowWebApplicationFactory
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace SparkFlow.IntegrationTests;

public sealed class SparkFlowWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseDirectory = Path.Combine(
        AppContext.BaseDirectory,
        "TestDatabases");

    private readonly string _databasePath;

    public SparkFlowWebApplicationFactory()
    {
        Directory.CreateDirectory(_databaseDirectory);
        _databasePath = Path.Combine(_databaseDirectory, $"sparkflow-tests-{Guid.NewGuid():N}.db");
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__SparkFlowDb",
            $"Data Source={_databasePath}");

        builder.UseEnvironment("Development");
        return base.CreateHost(builder);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        DeleteDatabaseIfPresent();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        DeleteDatabaseIfPresent();
    }

    private void DeleteDatabaseIfPresent()
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__SparkFlowDb", null);

        try
        {
            if (File.Exists(_databasePath))
            {
                File.Delete(_databasePath);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
