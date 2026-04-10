// -----------------------------------------------------------------------------
// File: FarmGoalStatus.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/FarmGoalStatus.cs
// Summary:
//   Defines the lifecycle states for farm goals.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum FarmGoalStatus
{
    Active = 0,
    Replaced = 1,
    Completed = 2,
    Cancelled = 3
}
