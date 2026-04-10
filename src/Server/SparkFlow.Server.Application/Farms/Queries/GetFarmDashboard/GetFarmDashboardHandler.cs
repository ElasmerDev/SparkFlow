// -----------------------------------------------------------------------------
// File: GetFarmDashboardHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Queries/GetFarmDashboard/GetFarmDashboardHandler.cs
// Summary:
//   Retrieves a single farm dashboard payload.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Queries.GetFarmDashboard;

public sealed class GetFarmDashboardHandler : IRequestHandler<GetFarmDashboardQuery, ServiceResult<FarmDashboardResponse>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;

    public GetFarmDashboardHandler(
        IFarmGoalRepository farmGoalRepository,
        IFarmRepository farmRepository,
        IFarmSnapshotRepository farmSnapshotRepository)
    {
        _farmGoalRepository = farmGoalRepository;
        _farmRepository = farmRepository;
        _farmSnapshotRepository = farmSnapshotRepository;
    }

    public async Task<ServiceResult<FarmDashboardResponse>> Handle(
        GetFarmDashboardQuery request,
        CancellationToken cancellationToken)
    {
        var farm = await _farmRepository.GetByIdAsync(request.FarmId, cancellationToken);
        if (farm == null)
        {
            return ServiceResult<FarmDashboardResponse>.Failure(ServiceError.NotFound("Farm was not found."));
        }

        var summary = await FarmMappings.BuildSummaryAsync(
            farm,
            _farmGoalRepository,
            _farmSnapshotRepository,
            cancellationToken);

        return ServiceResult.Success(new FarmDashboardResponse
        {
            Farm = summary
        });
    }
}
