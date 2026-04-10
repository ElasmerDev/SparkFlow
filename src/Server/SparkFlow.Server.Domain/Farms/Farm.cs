// -----------------------------------------------------------------------------
// File: Farm.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Farms/Farm.cs
// Summary:
//   Represents one War and Order farm tracked by the server.
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Enums;

namespace SparkFlow.Server.Domain.Farms;

public class Farm
{
    private Farm()
    {
    }

    public Farm(
        Guid agentId,
        string profileId,
        string gameId,
        string displayName,
        DateTimeOffset createdAtUtc)
    {
        if (agentId == Guid.Empty)
        {
            throw new ArgumentException("AgentId is required.", nameof(agentId));
        }

        if (string.IsNullOrWhiteSpace(profileId))
        {
            throw new ArgumentException("ProfileId is required.", nameof(profileId));
        }

        if (string.IsNullOrWhiteSpace(gameId))
        {
            throw new ArgumentException("GameId is required.", nameof(gameId));
        }

        FarmId = Guid.NewGuid();
        AgentId = agentId;
        ProfileId = profileId.Trim();
        GameId = gameId.Trim();
        DisplayName = string.IsNullOrWhiteSpace(displayName)
            ? ProfileId
            : displayName.Trim();
        Status = FarmStatus.Stopped;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid FarmId { get; private set; }

    public Guid AgentId { get; private set; }

    public string ProfileId { get; private set; } = string.Empty;

    public string GameId { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public FarmStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public DateTimeOffset? LastStartedAtUtc { get; private set; }

    public DateTimeOffset? LastStoppedAtUtc { get; private set; }

    public DateTimeOffset? LastProgressAtUtc { get; private set; }

    public string? LastError { get; private set; }

    public void Start(DateTimeOffset utcNow)
    {
        if (Status == FarmStatus.Completed)
        {
            throw new InvalidOperationException("Completed farms cannot be started again.");
        }

        Status = FarmStatus.Running;
        LastStartedAtUtc = utcNow;
        LastError = null;
        UpdatedAtUtc = utcNow;
    }

    public void Stop(DateTimeOffset utcNow)
    {
        Status = FarmStatus.Stopped;
        LastStoppedAtUtc = utcNow;
        UpdatedAtUtc = utcNow;
    }

    public void Block(string errorMessage, DateTimeOffset utcNow)
    {
        Status = FarmStatus.Blocked;
        LastError = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage.Trim();
        UpdatedAtUtc = utcNow;
    }

    public void MarkCompleted(DateTimeOffset utcNow)
    {
        Status = FarmStatus.Completed;
        LastError = null;
        UpdatedAtUtc = utcNow;
    }

    public void MarkProgress(DateTimeOffset utcNow)
    {
        LastProgressAtUtc = utcNow;
        LastError = null;
        UpdatedAtUtc = utcNow;
    }

    public void Touch(DateTimeOffset utcNow)
    {
        UpdatedAtUtc = utcNow;
    }
}
