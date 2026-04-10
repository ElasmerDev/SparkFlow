// -----------------------------------------------------------------------------
// File: UpdateFarmGoalRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Requests/UpdateFarmGoalRequest.cs
// Summary:
//   Request payload for updating the active goal assigned to a farm.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Requests;

public sealed class UpdateFarmGoalRequest
{
    public string GoalKind { get; set; } = "ReachCastleLevel";

    public int? TargetCastleLevel { get; set; }

    public int Priority { get; set; } = 100;
}
