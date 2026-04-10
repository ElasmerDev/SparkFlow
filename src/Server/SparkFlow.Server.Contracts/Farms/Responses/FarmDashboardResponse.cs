// -----------------------------------------------------------------------------
// File: FarmDashboardResponse.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Farms/Responses/FarmDashboardResponse.cs
// Summary:
//   Full dashboard response for a single farm.
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Farms.Responses;

public sealed class FarmDashboardResponse
{
    public FarmSummaryDto Farm { get; set; } = new();
}
