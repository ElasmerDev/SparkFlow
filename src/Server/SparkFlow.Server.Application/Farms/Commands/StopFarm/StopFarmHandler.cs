// -----------------------------------------------------------------------------
// File: StopFarmHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StopFarm/StopFarmHandler.cs
// Summary:
//   Stops an existing farm.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.StopFarm;

public sealed class StopFarmHandler : IRequestHandler<StopFarmCommand, ServiceResult<FarmSummaryDto>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;
    private readonly IServerClock _serverClock;

    public StopFarmHandler(
        IFarmGoalRepository farmGoalRepository,
        IFarmRepository farmRepository,
        IFarmSnapshotRepository farmSnapshotRepository,
        IServerClock serverClock)
    {
        _farmGoalRepository = farmGoalRepository;
        _farmRepository = farmRepository;
        _farmSnapshotRepository = farmSnapshotRepository;
        _serverClock = serverClock;
    }

    public async Task<ServiceResult<FarmSummaryDto>> Handle(
        StopFarmCommand request,
        CancellationToken cancellationToken)
    {
        var farm = await _farmRepository.GetByIdAsync(request.FarmId, cancellationToken);
        if (farm == null)
        {
            return ServiceResult<FarmSummaryDto>.Failure(ServiceError.NotFound("Farm was not found."));
        }

        if (farm.Status == FarmStatus.Running || farm.Status == FarmStatus.Blocked)
        {
            farm.Stop(_serverClock.UtcNow);
            await _farmRepository.SaveChangesAsync(cancellationToken);
        }

        var goal = (await _farmGoalRepository.GetByFarmIdAsync(request.FarmId, cancellationToken)).FirstOrDefault();
        var snapshot = await _farmSnapshotRepository.GetLatestByFarmIdAsync(request.FarmId, cancellationToken);
        return ServiceResult.Success(FarmMappings.ToFarmSummaryDto(farm, goal, snapshot));
    }
}
