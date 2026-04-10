// -----------------------------------------------------------------------------
// File: CreateFarmCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/CreateFarm/CreateFarmCommand.cs
// Summary:
//   Command for creating a farm with an initial automation goal.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.CreateFarm;

public sealed class CreateFarmCommand : IRequest<ServiceResult<FarmSummaryDto>>
{
    public CreateFarmCommand(
        Guid agentId,
        string profileId,
        string gameId,
        string displayName,
        string goalKind,
        int? targetCastleLevel,
        int priority)
    {
        AgentId = agentId;
        ProfileId = profileId;
        GameId = gameId;
        DisplayName = displayName;
        GoalKind = goalKind;
        TargetCastleLevel = targetCastleLevel;
        Priority = priority;
    }

    public Guid AgentId { get; }

    public string ProfileId { get; }

    public string GameId { get; }

    public string DisplayName { get; }

    public string GoalKind { get; }

    public int? TargetCastleLevel { get; }

    public int Priority { get; }
}
