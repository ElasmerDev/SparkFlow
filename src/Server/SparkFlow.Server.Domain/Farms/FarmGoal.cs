// -----------------------------------------------------------------------------
// File: FarmGoal.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Farms/FarmGoal.cs
// Summary:
//   Represents the active or historical goal assigned to a farm.
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Enums;

namespace SparkFlow.Server.Domain.Farms;

public class FarmGoal
{
    private FarmGoal()
    {
    }

    public FarmGoal(
        Guid farmId,
        FarmGoalKind kind,
        string parametersJson,
        int priority,
        DateTimeOffset createdAtUtc)
    {
        if (farmId == Guid.Empty)
        {
            throw new ArgumentException("FarmId is required.", nameof(farmId));
        }

        FarmGoalId = Guid.NewGuid();
        FarmId = farmId;
        Kind = kind;
        ParametersJson = string.IsNullOrWhiteSpace(parametersJson) ? "{}" : parametersJson;
        Priority = priority;
        Status = FarmGoalStatus.Active;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid FarmGoalId { get; private set; }

    public Guid FarmId { get; private set; }

    public FarmGoalKind Kind { get; private set; }

    public string ParametersJson { get; private set; } = "{}";

    public int Priority { get; private set; }

    public FarmGoalStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Replace(DateTimeOffset utcNow)
    {
        Status = FarmGoalStatus.Replaced;
        UpdatedAtUtc = utcNow;
    }

    public void Complete(DateTimeOffset utcNow)
    {
        Status = FarmGoalStatus.Completed;
        UpdatedAtUtc = utcNow;
    }

    public void Cancel(DateTimeOffset utcNow)
    {
        Status = FarmGoalStatus.Cancelled;
        UpdatedAtUtc = utcNow;
    }
}
