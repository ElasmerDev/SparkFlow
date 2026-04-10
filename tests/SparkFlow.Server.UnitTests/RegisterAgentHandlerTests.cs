// -----------------------------------------------------------------------------
// File: RegisterAgentHandlerTests.cs
// Path: ./tests/SparkFlow.Server.UnitTests/RegisterAgentHandlerTests.cs
// Summary:
//   Implements the RegisterAgentHandlerTests component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentHandlerTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using Microsoft.Extensions.Logging.Abstractions;
using SparkFlow.Server.Application.Agents.Commands.RegisterAgent;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Interfaces;
using SparkFlow.Server.Domain.Jobs;
using SparkFlow.Shared.Core.Time;
using Xunit;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.UnitTests;

public sealed class RegisterAgentHandlerTests
{
    [Fact]
    public async Task Handle_CreatesNewAgent_AndReturnsRuntimeToken()
    {
        var repository = new InMemoryAgentRepository();
        var jobRepository = new InMemoryJobRepository();
        var clock = new FakeClock(DateTimeOffset.Parse("2026-04-02T00:00:00Z"));
        var handler = new RegisterAgentHandler(
            repository,
            jobRepository,
            clock,
            NullLogger<RegisterAgentHandler>.Instance);

        var result = await handler.Handle(
            new RegisterAgentCommand(
                "agent-1",
                "machine-1",
                "1.0.0",
                "Agent One",
                "host-1"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotEqual(Guid.Empty, result.Value!.AgentId);
        Assert.False(string.IsNullOrWhiteSpace(result.Value.WorkerAuthToken));
        Assert.Single(repository.Agents);
        Assert.Single(jobRepository.Jobs);
        Assert.Equal(result.Value.AgentId, jobRepository.Jobs[0].TargetAgentId);
        Assert.Equal("SparkFlow", jobRepository.Jobs[0].ModuleName);
        Assert.Equal("self-test", jobRepository.Jobs[0].TaskName);
        Assert.False(string.IsNullOrWhiteSpace(repository.Agents[0].AgentAuthTokenHash));
    }

    [Fact]
    public async Task Handle_ReturnsConflict_WhenInstallationIdBelongsToAnotherMachine()
    {
        var repository = new InMemoryAgentRepository();
        var jobRepository = new InMemoryJobRepository();
        repository.Agents.Add(new AgentEntity(
            "agent-1",
            "machine-1",
            "1.0.0",
            "Existing Agent",
            "host-1",
            DateTimeOffset.Parse("2026-04-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-04-01T00:00:00Z")));

        var handler = new RegisterAgentHandler(
            repository,
            jobRepository,
            new FakeClock(DateTimeOffset.Parse("2026-04-02T00:00:00Z")),
            NullLogger<RegisterAgentHandler>.Instance);

        var result = await handler.Handle(
            new RegisterAgentCommand(
                "agent-1",
                "machine-2",
                "1.0.0",
                "Conflicting Agent",
                "host-2"),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("installation_conflict", result.Error!.Code);
        Assert.Single(repository.Agents);
        Assert.Empty(jobRepository.Jobs);
    }

    private sealed class InMemoryAgentRepository : IAgentRepository
    {
        public List<AgentEntity> Agents { get; } = new();

        public Task<AgentEntity?> GetByIdAsync(Guid agentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Agents.SingleOrDefault(agent => agent.AgentId == agentId));

        public Task<AgentEntity?> GetByAgentIdAsync(string agentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Agents.SingleOrDefault(agent => agent.InstallationId == agentId));

        public Task<AgentEntity?> GetByInstallationIdAsync(string installationId, CancellationToken cancellationToken = default)
            => Task.FromResult(Agents.SingleOrDefault(agent => agent.InstallationId == installationId));

        public Task<AgentEntity?> GetByInstallationAndFingerprintAsync(
            string installationId,
            string machineFingerprint,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Agents.SingleOrDefault(agent =>
                agent.InstallationId == installationId &&
                agent.MachineFingerprint == machineFingerprint));

        public Task<AgentEntity?> GetByAuthTokenHashAsync(string authTokenHash, CancellationToken cancellationToken = default)
            => Task.FromResult(Agents.SingleOrDefault(agent => agent.AgentAuthTokenHash == authTokenHash));

        public Task<IReadOnlyList<AgentEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<AgentEntity>>(Agents);

        public Task AddAsync(AgentEntity agent, CancellationToken cancellationToken = default)
        {
            Agents.Add(agent);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class InMemoryJobRepository : IJobRepository
    {
        public List<AutomationJob> Jobs { get; } = new();

        public Task<AutomationJob?> GetByIdAsync(Guid jobId, CancellationToken cancellationToken = default)
            => Task.FromResult(Jobs.SingleOrDefault(job => job.JobId == jobId));

        public Task<AutomationJob?> GetAssignedToAgentAsync(Guid agentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Jobs.SingleOrDefault(job => job.AssignedAgentId == agentId));

        public Task<AutomationJob?> GetNextPendingForAgentAsync(Guid agentId, CancellationToken cancellationToken = default)
            => Task.FromResult(Jobs.SingleOrDefault(job => job.TargetAgentId == null || job.TargetAgentId == agentId));

        public Task<IReadOnlyList<AutomationJob>> GetExpiredAssignedAsync(
            DateTimeOffset utcNow,
            CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<AutomationJob>>(Jobs.Where(job => job.IsLeaseExpired(utcNow)).ToList());

        public Task<bool> ExistsForTargetAgentAsync(
            Guid targetAgentId,
            string moduleName,
            string taskName,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Jobs.Any(job =>
                job.TargetAgentId == targetAgentId &&
                job.ModuleName == moduleName &&
                job.TaskName == taskName));

        public Task AddAsync(AutomationJob job, CancellationToken cancellationToken = default)
        {
            Jobs.Add(job);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
