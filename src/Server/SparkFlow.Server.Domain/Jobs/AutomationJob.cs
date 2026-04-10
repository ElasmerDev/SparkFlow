// -----------------------------------------------------------------------------
// File: AutomationJob.cs
// Path: ./src/Server/SparkFlow.Server.Domain/Jobs/AutomationJob.cs
// Summary:
//   Implements the AutomationJob component.
//
// Responsibilities:
//   - Provide the implementation for AutomationJob
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Server.Domain.Enums;

namespace SparkFlow.Server.Domain.Jobs;

public class AutomationJob
{
    private AutomationJob()
    {
    }

    public AutomationJob(
        string moduleName,
        string taskName,
        string payloadJson,
        DateTimeOffset createdAtUtc,
        Guid? targetAgentId = null)
    {
        if (string.IsNullOrWhiteSpace(moduleName))
        {
            throw new ArgumentException("ModuleName is required.", nameof(moduleName));
        }

        if (string.IsNullOrWhiteSpace(taskName))
        {
            throw new ArgumentException("TaskName is required.", nameof(taskName));
        }

        JobId = Guid.NewGuid();
        ModuleName = moduleName;
        TaskName = taskName;
        PayloadJson = payloadJson ?? "{}";
        CreatedAtUtc = createdAtUtc;
        TargetAgentId = targetAgentId;
        Status = JobStatus.Pending;
    }

    public Guid JobId { get; private set; }
    public Guid? TargetAgentId { get; private set; }
    public Guid? AssignedAgentId { get; private set; }
    public string ModuleName { get; private set; } = string.Empty;
    public string TaskName { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = "{}";
    public JobStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? AssignedAtUtc { get; private set; }
    public DateTimeOffset? LeaseExpiresAtUtc { get; private set; }
    public DateTimeOffset? StartedAtUtc { get; private set; }
    public DateTimeOffset? CompletedAtUtc { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string? OutputJson { get; private set; }

    public bool CanBeAssignedTo(Guid agentId)
    {
        return agentId != Guid.Empty &&
               Status == JobStatus.Pending &&
               (TargetAgentId is null || TargetAgentId == agentId);
    }

    public bool IsAssignedTo(Guid agentId)
    {
        return AssignedAgentId == agentId;
    }

    public void AssignTo(Guid agentId, DateTimeOffset utcNow, TimeSpan leaseDuration)
    {
        if (!CanBeAssignedTo(agentId))
        {
            throw new InvalidOperationException("The job cannot be assigned to the requested Agent.");
        }

        if (leaseDuration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(leaseDuration));
        }

        AssignedAgentId = agentId;
        AssignedAtUtc = utcNow;
        LeaseExpiresAtUtc = utcNow.Add(leaseDuration);
        AttemptCount += 1;
        Status = JobStatus.Assigned;
        ErrorMessage = null;
        OutputJson = null;
        StartedAtUtc = null;
        CompletedAtUtc = null;
    }

    public bool IsLeaseExpired(DateTimeOffset utcNow)
    {
        return Status == JobStatus.Assigned &&
               LeaseExpiresAtUtc is not null &&
               LeaseExpiresAtUtc <= utcNow;
    }

    public void RequeueForRetry()
    {
        if (Status != JobStatus.Assigned)
        {
            throw new InvalidOperationException("Only assigned jobs can be re-queued.");
        }

        AssignedAgentId = null;
        AssignedAtUtc = null;
        LeaseExpiresAtUtc = null;
        StartedAtUtc = null;
        CompletedAtUtc = null;
        ErrorMessage = null;
        OutputJson = null;
        Status = JobStatus.Pending;
    }

    public void MarkSucceeded(
        Guid agentId,
        DateTimeOffset startedAtUtc,
        DateTimeOffset completedAtUtc,
        string? outputJson)
    {
        EnsureAssignedAgent(agentId);

        Status = JobStatus.Succeeded;
        LeaseExpiresAtUtc = null;
        StartedAtUtc = startedAtUtc;
        CompletedAtUtc = completedAtUtc;
        OutputJson = outputJson;
        ErrorMessage = null;
    }

    public void MarkFailed(
        Guid agentId,
        DateTimeOffset startedAtUtc,
        DateTimeOffset completedAtUtc,
        string? errorMessage,
        string? outputJson,
        JobStatus failureStatus = JobStatus.Failed)
    {
        if (failureStatus is not (JobStatus.Failed or JobStatus.Cancelled))
        {
            throw new ArgumentOutOfRangeException(nameof(failureStatus));
        }

        EnsureAssignedAgent(agentId);

        Status = failureStatus;
        LeaseExpiresAtUtc = null;
        StartedAtUtc = startedAtUtc;
        CompletedAtUtc = completedAtUtc;
        ErrorMessage = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage;
        OutputJson = outputJson;
    }

    private void EnsureAssignedAgent(Guid agentId)
    {
        if (agentId == Guid.Empty)
        {
            throw new ArgumentException("AgentId is required.", nameof(agentId));
        }

        if (AssignedAgentId != agentId)
        {
            throw new InvalidOperationException("The job is not assigned to the requested Agent.");
        }

        if (Status != JobStatus.Assigned)
        {
            throw new InvalidOperationException("Only assigned jobs can be completed.");
        }
    }
}
