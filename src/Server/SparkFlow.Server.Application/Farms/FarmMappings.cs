// -----------------------------------------------------------------------------
// File: FarmMappings.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/FarmMappings.cs
// Summary:
//   Shared mapping and goal-parsing helpers for farm application flows.
// -----------------------------------------------------------------------------
using System.Text.Json;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms;

internal static class FarmMappings
{
    public static async Task<FarmSummaryDto> BuildSummaryAsync(
        Farm farm,
        IFarmGoalRepository goalRepository,
        IFarmSnapshotRepository snapshotRepository,
        CancellationToken cancellationToken)
    {
        var goals = await goalRepository.GetByFarmIdAsync(farm.FarmId, cancellationToken);
        var latestGoal = goals.FirstOrDefault();
        var latestSnapshot = await snapshotRepository.GetLatestByFarmIdAsync(farm.FarmId, cancellationToken);
        return ToFarmSummaryDto(farm, latestGoal, latestSnapshot);
    }

    public static FarmSummaryDto ToFarmSummaryDto(
        Farm farm,
        FarmGoal? goal,
        FarmSnapshot? snapshot)
    {
        return new FarmSummaryDto
        {
            FarmId = farm.FarmId,
            AgentId = farm.AgentId,
            ProfileId = farm.ProfileId,
            GameId = farm.GameId,
            DisplayName = farm.DisplayName,
            Status = farm.Status.ToString(),
            LastError = farm.LastError,
            CreatedAtUtc = farm.CreatedAtUtc,
            UpdatedAtUtc = farm.UpdatedAtUtc,
            LastProgressAtUtc = farm.LastProgressAtUtc,
            Goal = ToFarmGoalDto(goal),
            Snapshot = ToFarmSnapshotDto(snapshot)
        };
    }

    public static ServiceResult<ResolvedFarmGoalDefinition> ResolveGoalDefinition(
        string goalKind,
        int? targetCastleLevel,
        int priority)
    {
        if (string.IsNullOrWhiteSpace(goalKind))
        {
            return ServiceResult<ResolvedFarmGoalDefinition>.Failure(
                ServiceError.Validation("GoalKind is required."));
        }

        if (!Enum.TryParse<FarmGoalKind>(goalKind.Trim(), ignoreCase: true, out var parsedKind))
        {
            return ServiceResult<ResolvedFarmGoalDefinition>.Failure(
                ServiceError.Validation($"Unsupported goal kind '{goalKind}'."));
        }

        return parsedKind switch
        {
            FarmGoalKind.ReachCastleLevel => ResolveReachCastleLevelGoal(targetCastleLevel, priority),
            _ => ServiceResult<ResolvedFarmGoalDefinition>.Failure(
                ServiceError.Validation($"Unsupported goal kind '{goalKind}'."))
        };
    }

    public static bool IsSatisfied(FarmGoal goal, FarmSnapshot snapshot)
    {
        if (goal.Kind == FarmGoalKind.ReachCastleLevel)
        {
            return snapshot.CastleLevel.HasValue &&
                   TryReadTargetCastleLevel(goal.ParametersJson, out var targetCastleLevel) &&
                   snapshot.CastleLevel.Value >= targetCastleLevel;
        }

        return false;
    }

    private static ServiceResult<ResolvedFarmGoalDefinition> ResolveReachCastleLevelGoal(
        int? targetCastleLevel,
        int priority)
    {
        if (!targetCastleLevel.HasValue || targetCastleLevel.Value <= 0)
        {
            return ServiceResult<ResolvedFarmGoalDefinition>.Failure(
                ServiceError.Validation("TargetCastleLevel must be greater than 0."));
        }

        var parametersJson = JsonSerializer.Serialize(new ReachCastleLevelGoalParameters
        {
            TargetCastleLevel = targetCastleLevel.Value
        });

        return ServiceResult.Success(
            new ResolvedFarmGoalDefinition(
                FarmGoalKind.ReachCastleLevel,
                parametersJson,
                priority));
    }

    private static FarmGoalDto? ToFarmGoalDto(FarmGoal? goal)
    {
        if (goal == null)
        {
            return null;
        }

        TryReadTargetCastleLevel(goal.ParametersJson, out var targetCastleLevel);

        return new FarmGoalDto
        {
            FarmGoalId = goal.FarmGoalId,
            Kind = goal.Kind.ToString(),
            Status = goal.Status.ToString(),
            Priority = goal.Priority,
            TargetCastleLevel = targetCastleLevel,
            ParametersJson = goal.ParametersJson,
            CreatedAtUtc = goal.CreatedAtUtc,
            UpdatedAtUtc = goal.UpdatedAtUtc
        };
    }

    private static FarmSnapshotDto? ToFarmSnapshotDto(FarmSnapshot? snapshot)
    {
        if (snapshot == null)
        {
            return null;
        }

        return new FarmSnapshotDto
        {
            FarmSnapshotId = snapshot.FarmSnapshotId,
            CastleLevel = snapshot.CastleLevel,
            Food = snapshot.Food,
            Wood = snapshot.Wood,
            Stone = snapshot.Stone,
            Gold = snapshot.Gold,
            TroopCount = snapshot.TroopCount,
            ScreenState = snapshot.ScreenState,
            TutorialActive = snapshot.TutorialActive,
            RawStateJson = snapshot.RawStateJson,
            CapturedAtUtc = snapshot.CapturedAtUtc
        };
    }

    private static bool TryReadTargetCastleLevel(string parametersJson, out int? targetCastleLevel)
    {
        targetCastleLevel = null;

        if (string.IsNullOrWhiteSpace(parametersJson))
        {
            return false;
        }

        try
        {
            var parameters = JsonSerializer.Deserialize<ReachCastleLevelGoalParameters>(parametersJson);
            if (parameters?.TargetCastleLevel > 0)
            {
                targetCastleLevel = parameters.TargetCastleLevel;
                return true;
            }
        }
        catch (JsonException)
        {
        }

        return false;
    }

    internal sealed class ReachCastleLevelGoalParameters
    {
        public int TargetCastleLevel { get; set; }
    }
}

internal sealed record ResolvedFarmGoalDefinition(
    FarmGoalKind Kind,
    string ParametersJson,
    int Priority);
