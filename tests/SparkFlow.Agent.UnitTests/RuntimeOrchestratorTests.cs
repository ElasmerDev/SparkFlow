// -----------------------------------------------------------------------------
// File: RuntimeOrchestratorTests.cs
// Path: ./tests/SparkFlow.Agent.UnitTests/RuntimeOrchestratorTests.cs
// Summary:
//   Implements the RuntimeOrchestratorTests component.
//
// Responsibilities:
//   - Provide the implementation for RuntimeOrchestratorTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Agent.Contracts;
using SparkFlow.Agent.Runtime;
using GameContracts.Detection;
using GameContracts.Health;
using GameContracts.Lifecycle;
using GameContracts.Tasks;
using GameModules.WarAndOrder.Detection;
using GameModules.WarAndOrder.Health;
using GameModules.WarAndOrder.Lifecycle;
using GameModules.WarAndOrder.Module;
using GameModules.WarAndOrder.Ports.Fakes;
using GameModules.WarAndOrder.Tasks;
using SparkFlow.GameContracts;
using Xunit;

namespace SparkFlow.Agent.UnitTests;

public sealed class RuntimeOrchestratorTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsSuccess_ForSelfTestCommand()
    {
        var orchestrator = new RuntimeOrchestrator();

        var result = await orchestrator.ExecuteAsync(new AgentCommand(
            "SparkFlow.self-test",
            new Dictionary<string, string>
            {
                ["message"] = "hello",
                ["hostName"] = "test-host"
            }));

        Assert.Equal("Succeeded", result.Status);
        Assert.NotNull(result.OutputJson);
        Assert.Contains("hello", result.OutputJson);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsFailure_ForUnknownCommand()
    {
        var orchestrator = new RuntimeOrchestrator();

        var result = await orchestrator.ExecuteAsync(new AgentCommand("Unknown.command"));

        Assert.Equal("Failed", result.Status);
        Assert.Contains("No module is registered", result.ErrorMessage);
    }

    [Fact]
    public async Task ExecuteAsync_DispatchesRegisteredGameModule()
    {
        var modules = new IGameAutomationModule[]
        {
            CreateWarAndOrderModule()
        };

        var orchestrator = new RuntimeOrchestrator(modules);

        var result = await orchestrator.ExecuteAsync(new AgentCommand(
            "WarAndOrder.status-check",
            new Dictionary<string, string>
            {
                ["region"] = "eu-1",
                ["profile"] = "main"
            }));

        Assert.Equal("Succeeded", result.Status);
        Assert.NotNull(result.OutputJson);
        Assert.Contains("WarAndOrder", result.OutputJson);
        Assert.Contains("status-check", result.OutputJson);
        Assert.Contains("eu-1", result.OutputJson);
    }

    [Fact]
    public async Task ExecuteAsync_DispatchesRegisteredGameModule_ByGameIdAlias()
    {
        var orchestrator = new RuntimeOrchestrator(new[]
        {
            CreateWarAndOrderModule()
        });

        var result = await orchestrator.ExecuteAsync(new AgentCommand(
            "wao.status-check",
            new Dictionary<string, string>
            {
                ["profileId"] = "farm-02"
            }));

        Assert.Equal("Succeeded", result.Status);
        Assert.NotNull(result.OutputJson);
        Assert.Contains("\"gameId\":\"wao\"", result.OutputJson);
        Assert.Contains("farm-02", result.OutputJson);
    }

    [Fact]
    public async Task ExecuteAsync_DispatchesRegisteredTypedTask()
    {
        var orchestrator = new RuntimeOrchestrator(new[]
        {
            CreateWarAndOrderModule()
        });

        var result = await orchestrator.ExecuteAsync(new AgentCommand(
            "WarAndOrder.collect_resources",
            new Dictionary<string, string>
            {
                ["deviceId"] = "emulator-5554",
                ["profileId"] = "farm-01"
            }));

        Assert.Equal("Succeeded", result.Status);
        Assert.NotNull(result.OutputJson);
        Assert.Contains("collect_resources", result.OutputJson);
        Assert.Contains("Success", result.OutputJson);
    }

    private static WarAndOrderModule CreateWarAndOrderModule()
    {
        var device = new FakeDeviceAutomation();
        var emulator = new FakeEmulatorController();
        IGameLifecycle lifecycle = new WarAndOrderLifecycle(device, emulator);
        IGameDetector detector = new WarAndOrderDetector(device, emulator);
        IGameTask[] tasks =
        {
            new CollectResourcesTask(),
            new UpgradeBuildingTask()
        };
        IGameHealthCheck[] healthChecks =
        {
            new AdbConnectionHealthCheck(device, emulator)
        };

        return new WarAndOrderModule(lifecycle, detector, tasks, healthChecks);
    }
}
