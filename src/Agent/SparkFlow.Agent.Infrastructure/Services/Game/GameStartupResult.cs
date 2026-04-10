namespace SparkFlow.Agent.Infrastructure.Services.Game;

public sealed record GameStartupResult(
    bool Success,
    string Stage,
    string? InstanceId = null,
    string? DeviceId = null,
    string? Error = null);