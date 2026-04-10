// -----------------------------------------------------------------------------
// File: GetFarmDashboardQuery.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Queries/GetFarmDashboard/GetFarmDashboardQuery.cs
// Summary:
//   Query for retrieving the latest dashboard state for a single farm.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Queries.GetFarmDashboard;

public sealed class GetFarmDashboardQuery : IRequest<ServiceResult<FarmDashboardResponse>>
{
    public GetFarmDashboardQuery(Guid farmId)
    {
        FarmId = farmId;
    }

    public Guid FarmId { get; }
}
