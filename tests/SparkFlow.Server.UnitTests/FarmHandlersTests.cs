using SparkFlow.Server.Application.Common.Abstractions;
using SparkFlow.Server.Application.Farms.Commands.CreateFarm;
using SparkFlow.Server.Application.Farms.Commands.RecordFarmSnapshot;
using SparkFlow.Server.Application.Farms.Commands.StartFarm;
using SparkFlow.Server.Application.Farms.Commands.StopFarm;
using SparkFlow.Server.Application.Farms.Commands.UpdateFarmGoal;
using SparkFlow.Server.Application.Farms.Queries.GetFarmDashboard;
using SparkFlow.Server.Application.Farms.Queries.GetFarms;
using SparkFlow.Server.Domain.Agents;
using SparkFlow.Server.Domain.Enums;
using SparkFlow.Server.Domain.Farms;
using SparkFlow.Server.Domain.Interfaces;
using Xunit;
using AgentEntity = SparkFlow.Server.Domain.Agents.Agent;

namespace SparkFlow.Server.UnitTests;

public sealed class FarmHandlersTests
{
    [Fact]
    public async Task CreateFarm_CreatesFarmAndInitialGoal()
    {
        var agentRepository = new InMemoryAgentRepository();
        var farmRepository = new InMemoryFarmRepository();
        var farmGoalRepository = new InMemoryFarmGoalRepository();
        var farmSnapshotRepository = new InMemoryFarmSnapshotRepository();
        var clock = new FakeServerClock(DateTimeOffset.Parse("2026-04-07T00:00:00Z"));

        agentRepository.Agents.Add(new AgentEntity(
            "agent-1",
            "machine-1",
            "1.0.0",
            "Agent One",
            "host-1",
            clock.UtcNow,
            clock.UtcNow));

        var handler = new CreateFarmHandler(
            agentRepository,
            farmGoalRepository,
            farmRepository,
            clock);

        var result = await handler.Handle(
            new CreateFarmCommand(
                agentRepository.Agents[0].AgentId,
                "profile-1",
                "wao",
                "Farm One",
                "ReachCastleLevel",
                15,
                100),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Single(farmRepository.Farms);
        Assert.Single(farmGoalRepository.Goals);
        Assert.Equal("Farm One", result.Value!.DisplayName);
        Assert.Equal("ReachCastleLevel", result.Value.Goal!.Kind);
        Assert.Equal(15, result.Value.Goal.TargetCastleLevel);
        Assert.Equal(FarmStatus.Stopped, farmRepository.Farms[0].Status);
    }

    [Fact]
    public async Task StartAndStopFarm_TransitionsStatus()
    {
        var setup = CreateFarmSetup();
        var farm = setup.CreateFarmWithGoal(targetCastleLevel: 15);

        var startHandler = new StartFarmHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository,
            setup.Clock);

        var startResult = await startHandler.Handle(new StartFarmCommand(farm.FarmId), CancellationToken.None);

        Assert.True(startResult.IsSuccess);
        Assert.Equal(FarmStatus.Running, setup.FarmRepository.Farms[0].Status);

        setup.Clock.Advance(TimeSpan.FromMinutes(5));

        var stopHandler = new StopFarmHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository,
            setup.Clock);

        var stopResult = await stopHandler.Handle(new StopFarmCommand(farm.FarmId), CancellationToken.None);

        Assert.True(stopResult.IsSuccess);
        Assert.Equal(FarmStatus.Stopped, setup.FarmRepository.Farms[0].Status);
        Assert.NotNull(setup.FarmRepository.Farms[0].LastStoppedAtUtc);
    }

    [Fact]
    public async Task UpdateFarmGoal_ReplacesExistingGoal()
    {
        var setup = CreateFarmSetup();
        var farm = setup.CreateFarmWithGoal(targetCastleLevel: 12);
        var originalGoal = setup.FarmGoalRepository.Goals.Single();

        setup.Clock.Advance(TimeSpan.FromMinutes(10));

        var handler = new UpdateFarmGoalHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository,
            setup.Clock);

        var result = await handler.Handle(
            new UpdateFarmGoalCommand(farm.FarmId, "ReachCastleLevel", 15, 200),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(FarmGoalStatus.Replaced, originalGoal.Status);
        Assert.Equal(2, setup.FarmGoalRepository.Goals.Count);
        Assert.Equal(15, result.Value!.Goal!.TargetCastleLevel);
        Assert.Equal(
            FarmGoalStatus.Active,
            setup.FarmGoalRepository.Goals.OrderByDescending(x => x.CreatedAtUtc).First().Status);
    }

    [Fact]
    public async Task RecordFarmSnapshot_CompletesFarmWhenGoalSatisfied()
    {
        var setup = CreateFarmSetup();
        var farm = setup.CreateFarmWithGoal(targetCastleLevel: 15);

        var handler = new RecordFarmSnapshotHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository,
            setup.Clock);

        var result = await handler.Handle(
            new RecordFarmSnapshotCommand(
                farm.FarmId,
                15,
                1000,
                1000,
                1000,
                100,
                5000,
                "City",
                tutorialActive: false,
                rawStateJson: "{\"castleLevel\":15}"),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(setup.FarmSnapshotRepository.Snapshots);
        Assert.Equal(FarmStatus.Completed, setup.FarmRepository.Farms[0].Status);
        Assert.Equal(FarmGoalStatus.Completed, setup.FarmGoalRepository.Goals[0].Status);
        Assert.Equal(15, result.Value!.Snapshot!.CastleLevel);
    }

    [Fact]
    public async Task StartFarm_ReturnsConflict_WhenFarmIsAlreadyCompleted()
    {
        var setup = CreateFarmSetup();
        var farm = setup.CreateFarmWithGoal(targetCastleLevel: 15);
        setup.FarmGoalRepository.Goals[0].Complete(setup.Clock.UtcNow);
        setup.FarmRepository.Farms[0].MarkCompleted(setup.Clock.UtcNow);

        var handler = new StartFarmHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository,
            setup.Clock);

        var result = await handler.Handle(new StartFarmCommand(farm.FarmId), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("conflict", result.Error!.Code);
    }

    [Fact]
    public async Task Queries_ReturnDashboardAndListing()
    {
        var setup = CreateFarmSetup();
        var farm = setup.CreateFarmWithGoal(targetCastleLevel: 15);
        setup.FarmSnapshotRepository.Snapshots.Add(new FarmSnapshot(
            farm.FarmId,
            10,
            100,
            100,
            100,
            10,
            1000,
            "City",
            tutorialActive: false,
            rawStateJson: "{}",
            capturedAtUtc: setup.Clock.UtcNow));

        var dashboardHandler = new GetFarmDashboardHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository);

        var dashboard = await dashboardHandler.Handle(
            new GetFarmDashboardQuery(farm.FarmId),
            CancellationToken.None);

        Assert.True(dashboard.IsSuccess);
        Assert.Equal(farm.FarmId, dashboard.Value!.Farm.FarmId);
        Assert.Equal(10, dashboard.Value.Farm.Snapshot!.CastleLevel);

        var listHandler = new GetFarmsHandler(
            setup.FarmGoalRepository,
            setup.FarmRepository,
            setup.FarmSnapshotRepository);

        var list = await listHandler.Handle(new GetFarmsQuery(), CancellationToken.None);

        Assert.True(list.IsSuccess);
        Assert.Single(list.Value!);
        Assert.Equal(farm.FarmId, list.Value![0].FarmId);
    }

    private static FarmTestSetup CreateFarmSetup()
    {
        var clock = new FakeServerClock(DateTimeOffset.Parse("2026-04-07T00:00:00Z"));
        var agentRepository = new InMemoryAgentRepository();
        var farmRepository = new InMemoryFarmRepository();
        var farmGoalRepository = new InMemoryFarmGoalRepository();
        var farmSnapshotRepository = new InMemoryFarmSnapshotRepository();

        agentRepository.Agents.Add(new AgentEntity(
            "agent-1",
            "machine-1",
            "1.0.0",
            "Agent One",
            "host-1",
            clock.UtcNow,
            clock.UtcNow));

        return new FarmTestSetup(
            agentRepository,
            farmRepository,
            farmGoalRepository,
            farmSnapshotRepository,
            clock);
    }

    private sealed class FarmTestSetup
    {
        public FarmTestSetup(
            InMemoryAgentRepository agentRepository,
            InMemoryFarmRepository farmRepository,
            InMemoryFarmGoalRepository farmGoalRepository,
            InMemoryFarmSnapshotRepository farmSnapshotRepository,
            FakeServerClock clock)
        {
            AgentRepository = agentRepository;
            FarmRepository = farmRepository;
            FarmGoalRepository = farmGoalRepository;
            FarmSnapshotRepository = farmSnapshotRepository;
            Clock = clock;
        }

        public InMemoryAgentRepository AgentRepository { get; }

        public InMemoryFarmRepository FarmRepository { get; }

        public InMemoryFarmGoalRepository FarmGoalRepository { get; }

        public InMemoryFarmSnapshotRepository FarmSnapshotRepository { get; }

        public FakeServerClock Clock { get; }

        public Farm CreateFarmWithGoal(int targetCastleLevel)
        {
            var farm = new Farm(
                AgentRepository.Agents[0].AgentId,
                "profile-1",
                "wao",
                "Farm One",
                Clock.UtcNow);

            var goal = new FarmGoal(
                farm.FarmId,
                FarmGoalKind.ReachCastleLevel,
                $"{{\"TargetCastleLevel\":{targetCastleLevel}}}",
                100,
                Clock.UtcNow);

            FarmRepository.Farms.Add(farm);
            FarmGoalRepository.Goals.Add(goal);
            return farm;
        }
    }

    private sealed class FakeServerClock : IServerClock
    {
        public FakeServerClock(DateTimeOffset utcNow)
        {
            UtcNow = utcNow;
        }

        public DateTimeOffset UtcNow { get; private set; }

        public void Advance(TimeSpan duration)
        {
            UtcNow = UtcNow.Add(duration);
        }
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

    private sealed class InMemoryFarmRepository : IFarmRepository
    {
        public List<Farm> Farms { get; } = new();

        public Task<Farm?> GetByIdAsync(Guid farmId, CancellationToken cancellationToken = default)
            => Task.FromResult(Farms.SingleOrDefault(farm => farm.FarmId == farmId));

        public Task<IReadOnlyList<Farm>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<Farm>>(Farms.OrderByDescending(x => x.UpdatedAtUtc).ToList());

        public Task<bool> ExistsForAgentProfileAsync(
            Guid agentId,
            string profileId,
            CancellationToken cancellationToken = default)
            => Task.FromResult(Farms.Any(farm => farm.AgentId == agentId && farm.ProfileId == profileId));

        public Task AddAsync(Farm farm, CancellationToken cancellationToken = default)
        {
            Farms.Add(farm);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class InMemoryFarmGoalRepository : IFarmGoalRepository
    {
        public List<FarmGoal> Goals { get; } = new();

        public Task<FarmGoal?> GetActiveByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
            => Task.FromResult(Goals
                .Where(goal => goal.FarmId == farmId && goal.Status == FarmGoalStatus.Active)
                .OrderByDescending(goal => goal.CreatedAtUtc)
                .FirstOrDefault());

        public Task<IReadOnlyList<FarmGoal>> GetByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<FarmGoal>>(Goals
                .Where(goal => goal.FarmId == farmId)
                .OrderByDescending(goal => goal.CreatedAtUtc)
                .ToList());

        public Task AddAsync(FarmGoal goal, CancellationToken cancellationToken = default)
        {
            Goals.Add(goal);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class InMemoryFarmSnapshotRepository : IFarmSnapshotRepository
    {
        public List<FarmSnapshot> Snapshots { get; } = new();

        public Task<FarmSnapshot?> GetLatestByFarmIdAsync(Guid farmId, CancellationToken cancellationToken = default)
            => Task.FromResult(Snapshots
                .Where(snapshot => snapshot.FarmId == farmId)
                .OrderByDescending(snapshot => snapshot.CapturedAtUtc)
                .FirstOrDefault());

        public Task AddAsync(FarmSnapshot snapshot, CancellationToken cancellationToken = default)
        {
            Snapshots.Add(snapshot);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
