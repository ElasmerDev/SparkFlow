// -----------------------------------------------------------------------------
// File: CreateFarmHandler.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/CreateFarm/CreateFarmHandler.cs
// Summary:
//   Handles creation of a new farm and its initial goal.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.CreateFarm;

public sealed class CreateFarmHandler : IRequestHandler<CreateFarmCommand, ServiceResult<FarmSummaryDto>>
{
    private readonly IAgentRepository _agentRepository;
    private readonly IFarmGoalRepository _farmGoalRepository;
    private readonly IFarmRepository _farmRepository;
    private readonly IServerClock _serverClock;

    public CreateFarmHandler(
        IAgentRepository agentRepository,
        IFarmGoalRepository farmGoalRepository,
        IFarmRepository farmRepository,
        IServerClock serverClock)
    {
        _agentRepository = agentRepository;
        _farmGoalRepository = farmGoalRepository;
        _farmRepository = farmRepository;
        _serverClock = serverClock;
    }

    public async Task<ServiceResult<FarmSummaryDto>> Handle(
        CreateFarmCommand request,
        CancellationToken cancellationToken)
    {
        var agent = await _agentRepository.GetByIdAsync(request.AgentId, cancellationToken);
        if (agent == null)
        {
            return ServiceResult<FarmSummaryDto>.Failure(ServiceError.NotFound("Agent was not found."));
        }

        if (await _farmRepository.ExistsForAgentProfileAsync(request.AgentId, request.ProfileId, cancellationToken))
        {
            return ServiceResult<FarmSummaryDto>.Failure(
                ServiceError.Conflict("A farm for this agent/profile already exists."));
        }

        var goalDefinition = FarmMappings.ResolveGoalDefinition(
            request.GoalKind,
            request.TargetCastleLevel,
            request.Priority);

        if (goalDefinition.IsFailure)
        {
            return goalDefinition.ToFailure<FarmSummaryDto>();
        }

        var resolvedGoal = goalDefinition.EnsureValue();
        var utcNow = _serverClock.UtcNow;
        var farm = new Farm(
            request.AgentId,
            request.ProfileId,
            request.GameId,
            request.DisplayName,
            utcNow);

        var goal = new FarmGoal(
            farm.FarmId,
            resolvedGoal.Kind,
            resolvedGoal.ParametersJson,
            resolvedGoal.Priority,
            utcNow);

        await _farmRepository.AddAsync(farm, cancellationToken);
        await _farmGoalRepository.AddAsync(goal, cancellationToken);
        await _farmRepository.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success(FarmMappings.ToFarmSummaryDto(farm, goal, snapshot: null));
    }
}
