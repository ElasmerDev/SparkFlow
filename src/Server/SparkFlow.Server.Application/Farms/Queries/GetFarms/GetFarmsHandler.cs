// -----------------------------------------------------------------------------
// File: GetFarmsHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Queries/GetFarms/GetFarmsHandler.cs
// Summary:
//   Builds farm summaries for the dashboard listing.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Queries.GetFarms;

public sealed class GetFarmsHandler : IRequestHandler<GetFarmsQuery, ServiceResult<List<FarmSummaryDto>>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;

    public GetFarmsHandler(
        IFarmGoalRepository farmGoalRepository,
        IFarmRepository farmRepository,
        IFarmSnapshotRepository farmSnapshotRepository)
    {
        _farmGoalRepository = farmGoalRepository;
        _farmRepository = farmRepository;
        _farmSnapshotRepository = farmSnapshotRepository;
    }

    public async Task<ServiceResult<List<FarmSummaryDto>>> Handle(
        GetFarmsQuery request,
        CancellationToken cancellationToken)
    {
        var farms = await _farmRepository.GetAllAsync(cancellationToken);
        var results = new List<FarmSummaryDto>(farms.Count);

        foreach (var farm in farms)
        {
            results.Add(await FarmMappings.BuildSummaryAsync(
                farm,
                _farmGoalRepository,
                _farmSnapshotRepository,
                cancellationToken));
        }

        return ServiceResult.Success(results);
    }
}
