// -----------------------------------------------------------------------------
// File: RecordFarmSnapshotHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/RecordFarmSnapshot/RecordFarmSnapshotHandler.cs
// Summary:
//   Stores farm progress snapshots and auto-completes satisfied goals.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.RecordFarmSnapshot;

public sealed class RecordFarmSnapshotHandler : IRequestHandler<RecordFarmSnapshotCommand, ServiceResult<FarmSummaryDto>>
{
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IFarmSnapshotRepository _farmSnapshotRepository;
    private readonly IServerClock _serverClock;

    public RecordFarmSnapshotHandler(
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
        RecordFarmSnapshotCommand request,
        CancellationToken cancellationToken)
    {
        var farm = await _farmRepository.GetByIdAsync(request.FarmId, cancellationToken);
        if (farm == null)
        {
            return ServiceResult<FarmSummaryDto>.Failure(ServiceError.NotFound("Farm was not found."));
        }

        var utcNow = _serverClock.UtcNow;
        var snapshot = new FarmSnapshot(
            request.FarmId,
            request.CastleLevel,
            request.Food,
            request.Wood,
            request.Stone,
            request.Gold,
            request.TroopCount,
            request.ScreenState,
            request.TutorialActive,
            request.RawStateJson,
            utcNow);

        await _farmSnapshotRepository.AddAsync(snapshot, cancellationToken);

        var goal = (await _farmGoalRepository.GetByFarmIdAsync(request.FarmId, cancellationToken)).FirstOrDefault();
        if (goal?.Status == FarmGoalStatus.Active && FarmMappings.IsSatisfied(goal, snapshot))
        {
            goal.Complete(utcNow);
            farm.MarkCompleted(utcNow);
        }
        else
        {
            farm.MarkProgress(utcNow);
        }

        await _farmSnapshotRepository.SaveChangesAsync(cancellationToken);
        return ServiceResult.Success(FarmMappings.ToFarmSummaryDto(farm, goal, snapshot));
    }
}
