// -----------------------------------------------------------------------------
// File: UpdateFarmGoalCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/UpdateFarmGoal/UpdateFarmGoalCommand.cs
// Summary:
//   Command for replacing the active goal of an existing farm.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.UpdateFarmGoal;

public sealed class UpdateFarmGoalCommand : IRequest<ServiceResult<FarmSummaryDto>>
{
    public UpdateFarmGoalCommand(
        Guid farmId,
        string goalKind,
        int? targetCastleLevel,
        int priority)
    {
        FarmId = farmId;
        GoalKind = goalKind;
        TargetCastleLevel = targetCastleLevel;
        Priority = priority;
    }

    public Guid FarmId { get; }

    public string GoalKind { get; }

    public int? TargetCastleLevel { get; }

    public int Priority { get; }
}
