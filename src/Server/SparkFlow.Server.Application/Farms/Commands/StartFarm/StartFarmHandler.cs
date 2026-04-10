// -----------------------------------------------------------------------------
// File: StartFarmHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StartFarm/StartFarmHandler.cs
// Summary:
//   Starts a farm when it has an active goal.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.StartFarm;

public sealed class StartFarmHandler : IRequestHandler<StartFarmCommand, ServiceResult<FarmSummaryDto>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;
    private readonly IServerClock _serverClock;

    public StartFarmHandler(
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
        StartFarmCommand request,
        CancellationToken cancellationToken)
    {
        var farm = await _farmRepository.GetByIdAsync(request.FarmId, cancellationToken);
        if (farm == null)
        {
            return ServiceResult<FarmSummaryDto>.Failure(ServiceError.NotFound("Farm was not found."));
        }

        if (farm.Status == FarmStatus.Completed)
        {
            return ServiceResult<FarmSummaryDto>.Failure(
                ServiceError.Conflict("Completed farms cannot be started again."));
        }

        var activeGoal = await _farmGoalRepository.GetActiveByFarmIdAsync(request.FarmId, cancellationToken);
        if (activeGoal == null)
        {
            return ServiceResult<FarmSummaryDto>.Failure(
                ServiceError.Conflict("Farm must have an active goal before it can be started."));
        }

        if (farm.Status != FarmStatus.Running)
        {
            farm.Start(_serverClock.UtcNow);
            await _farmRepository.SaveChangesAsync(cancellationToken);
        }

        var snapshot = await _farmSnapshotRepository.GetLatestByFarmIdAsync(request.FarmId, cancellationToken);
        return ServiceResult.Success(FarmMappings.ToFarmSummaryDto(farm, activeGoal, snapshot));
    }
}
