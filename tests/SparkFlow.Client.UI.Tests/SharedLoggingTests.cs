// -----------------------------------------------------------------------------
// File: SharedLoggingTests.cs
// Path: ./tests/SparkFlow.Client.UI.Tests/SharedLoggingTests.cs
// Summary:
//   Verifies the unified logging flow used by the SparkFlow client.
//
// Responsibilities:
//   - Confirm that legacy MLogger writes land in the shared log store
//   - Confirm that the client logs page reads from the shared log store
//
// Notes:
//   - Keeps logging verification close to the client surface that consumes it
// -----------------------------------------------------------------------------
extern alias ModernUtilities;

using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SparkFlow.Client.ViewModels.Pages.Logs;
using SparkFlow.Shared.Logging.Extensions;
using SparkFlow.Shared.Logging.Models;
using SparkFlow.Shared.Logging.Services;
using Xunit;
using LogChannel = ModernUtilities::SparkFlow.External.Utilities.Types.LogChannel;
using MLogger = ModernUtilities::SparkFlow.External.Utilities.MLogger;

namespace SparkFlow.Client.UI.Tests;

public sealed class SharedLoggingTests
{
    [Fact]
    public void AddSparkFlowSerilog_CapturesLegacyMLoggerEntriesInSharedLogStore()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Application:ApplicationName"] = "SparkFlow.Client.UI.Tests",
                ["Application:EnvironmentName"] = "Test",
                ["Logging:MinimumLevel"] = "Debug",
                ["Logging:WriteToConsole"] = "false",
                ["Logging:WriteToDebug"] = "false",
                ["Logging:WriteToFile"] = "false"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSparkFlowSerilog(configuration, "SparkFlow.Client.UI.Tests");

        using var serviceProvider = services.BuildServiceProvider();

        var logStore = serviceProvider.GetRequiredService<ISparkFlowLogStore>();
        logStore.Clear();

        MLogger.Instance.Init();
        MLogger.Instance.Info(LogChannel.UI, "Shared logging bridge test", sessionId: 21);

        var entry = Assert.Single(logStore.GetSnapshot());
        Assert.Equal("UI", entry.Channel);
        Assert.Equal("INFO", entry.Level);
        Assert.Equal(21, entry.SessionId);
        Assert.Contains("Shared logging bridge test", entry.Message);
    }

    [Fact]
    public void LogsPageViewModel_LoadsEntriesFromSharedLogStore()
    {
        var logStore = new SparkFlowLogStore();
        logStore.Append(new SparkFlowLogEntry
        {
            Timestamp = new DateTimeOffset(2026, 4, 2, 10, 0, 0, TimeSpan.Zero),
            Channel = "UI",
            Level = "WARNING",
            Message = "Mapped from store",
            RunId = "run-77",
            ProfileId = "profile-09"
        });

        var viewModel = new LogsPageViewModel(logStore);

        var entry = Assert.Single(viewModel.Logs);
        Assert.Equal("UI", entry.Channel);
        Assert.Equal("run-77", entry.RunId);
        Assert.Equal("profile-09", entry.ProfileId);
        Assert.Equal("Mapped from store", entry.Text);
        Assert.Equal(ClientLogLevel.Warning, entry.Level);
    }
}
