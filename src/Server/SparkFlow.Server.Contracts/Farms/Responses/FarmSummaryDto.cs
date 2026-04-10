// -----------------------------------------------------------------------------
// File: FarmSummaryDto.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Responses/FarmSummaryDto.cs
// Summary:
//   Summary response model for farm listings.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Responses;

public sealed class FarmSummaryDto
{
    public Guid FarmId { get; set; }

    public Guid AgentId { get; set; }

    public string ProfileId { get; set; } = string.Empty;

    public string GameId { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? LastError { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }

    public DateTimeOffset? LastProgressAtUtc { get; set; }

    public FarmGoalDto? Goal { get; set; }

    public FarmSnapshotDto? Snapshot { get; set; }
}
