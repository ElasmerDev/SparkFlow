// -----------------------------------------------------------------------------
// File: JobRepository.cs
// Path: ./src/Server/SparkFlow.Server.Infrastructure/Repositories/JobRepository.cs
// Summary:
//   Implements the JobRepository component.
//
// Responsibilities:
//   - Provide the implementation for JobRepository
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.EntityFrameworkCore;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Domain.Jobs;
using SparkFlow.Server.Infrastructure.Persistence;

namespace SparkFlow.Server.Infrastructure.Repositories;

public sealed class JobRepository : IJobRepository
{
    private readonly AppDbContext _dbContext;

    public JobRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<AutomationJob?> GetByIdAsync(Guid jobId, CancellationToken cancellationToken = default)
    {
        return _dbContext.Jobs.SingleOrDefaultAsync(job => job.JobId == jobId, cancellationToken);
    }

    public Task<AutomationJob?> GetAssignedToAgentAsync(
        Guid agentId,
        CancellationToken cancellationToken = default)
    {
        return GetAssignedToAgentCoreAsync(agentId, cancellationToken);
    }

    public Task<AutomationJob?> GetNextPendingForAgentAsync(
        Guid agentId,
        CancellationToken cancellationToken = default)
    {
        return GetNextPendingForAgentCoreAsync(agentId, cancellationToken);
    }

    public Task<IReadOnlyList<AutomationJob>> GetExpiredAssignedAsync(
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
    {
        return GetExpiredAssignedCoreAsync(utcNow, cancellationToken);
    }

    public Task<bool> ExistsForTargetAgentAsync(
        Guid targetAgentId,
        string moduleName,
        string taskName,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Jobs.AnyAsync(
            job =>
                job.TargetAgentId == targetAgentId &&
                job.ModuleName == moduleName &&
                job.TaskName == taskName &&
                (job.Status == JobStatus.Pending || job.Status == JobStatus.Assigned),
            cancellationToken);
    }

    public async Task AddAsync(AutomationJob job, CancellationToken cancellationToken = default)
    {
        await _dbContext.Jobs.AddAsync(job, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<AutomationJob?> GetAssignedToAgentCoreAsync(
        Guid agentId,
        CancellationToken cancellationToken)
    {
        var jobs = await _dbContext.Jobs
            .Where(job => job.AssignedAgentId == agentId && job.Status == JobStatus.Assigned)
            .ToListAsync(cancellationToken);

        return jobs
            .OrderBy(job => job.AssignedAtUtc)
            .FirstOrDefault();
    }

    private async Task<AutomationJob?> GetNextPendingForAgentCoreAsync(
        Guid agentId,
        CancellationToken cancellationToken)
    {
        var jobs = await _dbContext.Jobs
            .Where(job =>
                job.Status == JobStatus.Pending &&
                (job.TargetAgentId == null || job.TargetAgentId == agentId))
            .ToListAsync(cancellationToken);

        return jobs
            .OrderBy(job => job.CreatedAtUtc)
            .FirstOrDefault();
    }

    private async Task<IReadOnlyList<AutomationJob>> GetExpiredAssignedCoreAsync(
        DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        var jobs = await _dbContext.Jobs
            .Where(job => job.Status == JobStatus.Assigned)
            .ToListAsync(cancellationToken);

        return jobs
            .Where(job => job.IsLeaseExpired(utcNow))
            .OrderBy(job => job.LeaseExpiresAtUtc)
            .ToList();
    }
}
