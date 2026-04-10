// -----------------------------------------------------------------------------
// File: UpdateFarmGoalHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/UpdateFarmGoal/UpdateFarmGoalHandler.cs
// Summary:
//   Replaces the active goal assigned to a farm.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.UpdateFarmGoal;

public sealed class UpdateFarmGoalHandler : IRequestHandler<UpdateFarmGoalCommand, ServiceResult<FarmSummaryDto>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;
    private readonly IServerClock _serverClock;

    public UpdateFarmGoalHandler(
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
        UpdateFarmGoalCommand request,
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
                ServiceError.Conflict("Completed farms cannot accept a new goal."));
        }

        var goalDefinition = FarmMappings.ResolveGoalDefinition(
            request.GoalKind,
            request.TargetCastleLevel,
            request.Priority);

        if (goalDefinition.IsFailure)
        {
            return goalDefinition.ToFailure<FarmSummaryDto>();
        }

        var activeGoal = await _farmGoalRepository.GetActiveByFarmIdAsync(request.FarmId, cancellationToken);
        var utcNow = _serverClock.UtcNow;
        activeGoal?.Replace(utcNow);

        var resolvedGoal = goalDefinition.EnsureValue();
        var goal = new FarmGoal(
            request.FarmId,
            resolvedGoal.Kind,
            resolvedGoal.ParametersJson,
            resolvedGoal.Priority,
            utcNow);

        farm.Touch(utcNow);

        await _farmGoalRepository.AddAsync(goal, cancellationToken);
        await _farmGoalRepository.SaveChangesAsync(cancellationToken);

        var snapshot = await _farmSnapshotRepository.GetLatestByFarmIdAsync(request.FarmId, cancellationToken);
        return ServiceResult.Success(FarmMappings.ToFarmSummaryDto(farm, goal, snapshot));
    }
}
