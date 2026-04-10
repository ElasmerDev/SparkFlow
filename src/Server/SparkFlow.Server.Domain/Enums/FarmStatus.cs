// -----------------------------------------------------------------------------
// File: FarmStatus.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Enums/FarmStatus.cs
// Summary:
//   Defines the lifecycle states for farms.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Domain.Enums;

public enum FarmStatus
{
    Stopped = 0,
    Running = 1,
    Blocked = 2,
    Completed = 3
}
