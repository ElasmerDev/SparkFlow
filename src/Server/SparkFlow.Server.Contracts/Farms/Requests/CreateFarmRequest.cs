// -----------------------------------------------------------------------------
// File: CreateFarmRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Requests/CreateFarmRequest.cs
// Summary:
//   Request payload for creating a new farm with an initial goal.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Requests;

public sealed class CreateFarmRequest
{
    public Guid AgentId { get; set; }

    public string ProfileId { get; set; } = string.Empty;

    public string GameId { get; set; } = "wao";

    public string DisplayName { get; set; } = string.Empty;

    public string GoalKind { get; set; } = "ReachCastleLevel";

    public int? TargetCastleLevel { get; set; }

    public int Priority { get; set; } = 100;
}
