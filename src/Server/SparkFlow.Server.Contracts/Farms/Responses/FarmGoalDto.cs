// -----------------------------------------------------------------------------
// File: FarmGoalDto.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Responses/FarmGoalDto.cs
// Summary:
//   Response model for the active goal assigned to a farm.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Responses;

public sealed class FarmGoalDto
{
    public Guid FarmGoalId { get; set; }

    public string Kind { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int Priority { get; set; }

    public int? TargetCastleLevel { get; set; }

    public string ParametersJson { get; set; } = "{}";

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
