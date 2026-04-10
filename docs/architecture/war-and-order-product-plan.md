<!-- -----------------------------------------------------------------------------
File: war-and-order-product-plan.md
Path: ./docs/architecture/war-and-order-product-plan.md
Summary:
  Practical product plan for turning SparkFlow into a production-ready
  War and Order farm automation product.

Responsibilities:
  - Ground the plan in the current SparkFlow codebase
  - Define the missing components and class boundaries
  - Provide an MVP-to-production roadmap

Notes:
  - Focuses on working software, resilience, and operator usability
  - Avoids speculative overengineering
----------------------------------------------------------------------------- -->

# SparkFlow War And Order Product Plan

## Executive Summary

SparkFlow already has the right top-level split:

- `Server` for authority and orchestration
- `Agent` for local execution
- `Client` for the desktop experience
- `Modules` for game-specific behavior

What it does not yet have is a single production path from:

1. create farm
2. choose goal
3. generate next best action
4. execute on emulator
5. persist new state
6. recover from failure
7. keep running unattended for hours

The shortest path to a real product is:

- keep the current server registration, heartbeat, and job polling foundation
- keep the client shell and account/device discovery foundation
- keep the modular game boundary
- replace the current string-only module execution path with a typed farm execution model
- finish the War and Order module around one narrow MVP goal first: `Castle Level 15`

## Current Reality In This Repo

The main blockers are concrete and visible in the current code:

- `src/Agent/SparkFlow.Agent.Runtime/RuntimeOrchestrator.cs` dispatches string commands to `SparkFlow.GameContracts.IGameModule.ExecuteAsync(...)`. This is enough for smoke tests, but not enough for long-running stateful game automation.
- `src/Modules/WarAndOrder/WarAndOrder.Module/Module/WarAndOrderModule.cs` already points toward a better design with `Lifecycle`, `Detector`, `Tasks`, and `HealthChecks`, but that contract is not the same contract used by the agent runtime today.
- `src/Contracts/SparkFlow.GameContracts/IGameModule.cs` and `src/Contracts/SparkFlow.GameContracts/Abstractions/IGameModule.cs` define two incompatible module models. This must be unified before real work continues.
- `src/Modules/WarAndOrder/WarAndOrder.Module/*` is scaffold-level. Detection, lifecycle, and tasks are mostly placeholders.
- `src/Server/SparkFlow.Server.Domain/*` currently models `Agent` and `AutomationJob`, but not `Farm`, `Goal`, `FarmState`, `ExecutionPlan`, `LicenseAssignment`, or `Progress`.
- `src/Client/SparkFlow.Client.ViewModels/Pages/Home/HomePageViewModel.cs` and `src/Client/SparkFlow.Client.ViewModels/Pages/Accounts/AccountsPageViewModel.cs` still contain sample/demo behavior mixed with useful runtime/device wiring.
- the client and shared runtime paths now resolve through the modern project layout, so product work should continue inside those boundaries and avoid reintroducing bridge-style dependencies

## Product Goal

The product should support this exact operator flow:

1. Install SparkFlow desktop
2. Complete setup wizard
3. Detect or configure emulator
4. Add a War and Order farm
5. Bind the farm to a device or emulator lane
6. Choose goal `Castle Level 15`
7. Click `Start`
8. Watch status updates and logs
9. Return later to see progress, blockers, or completion

## Architecture Decision

Use a server-authoritative, agent-executed, module-driven farm engine.

- Server decides what each farm is trying to achieve and stores all durable state.
- Agent owns emulator, ADB, watchdogs, retries, local snapshots, and safe execution.
- War and Order module converts farm state plus goal into concrete UI actions.
- Client becomes a thin operational surface over server state and local setup tasks.

Do not build a generic "supports every game" planning engine first.

Build one strong vertical:

- one game: War and Order
- one primary goal: Castle 15
- one stable execution lane per farm
- one typed plan-and-execute loop

## Target Architecture

```mermaid
flowchart LR
    C["Client Desktop"] --> S["Server API + Scheduler"]
    S --> DB["SQLite/Postgres"]
    S --> Q["Farm Job Queue"]
    A["Agent Host"] --> Q
    A --> E["Emulator + ADB"]
    A --> M["WarAndOrder Module"]
    M --> V["Vision + UI State"]
    M --> P["Planner + Tasks"]
    A --> L["Logs + Metrics + Recovery"]
```

## Keep, Refactor, Replace

### Keep

- server registration and heartbeat flow
- agent host background service
- server job leasing mechanics
- local identity store
- client shell and page navigation
- emulator/device discovery foundations already used by Accounts page

### Refactor

- game contracts into one typed model
- runtime orchestrator into a farm execution engine
- server jobs into farm-scoped work items
- client accounts page into farms and goals page

### Replace

- placeholder War and Order detection logic
- placeholder War and Order tasks
- demo cards and sample account seed data
- stringly typed payload-only execution as the primary automation model

## Required Contract Unification

This is the first architecture fix.

Create one single module contract model and remove the split between:

- `SparkFlow.GameContracts.IGameModule`
- `GameContracts.Abstractions.IGameModule`

Recommended unified model:

```csharp
namespace SparkFlow.GameContracts;

public interface IGameAutomationModule
{
    string GameId { get; }
    Task<GameBootstrapResult> EnsureReadyAsync(GameExecutionContext context, CancellationToken ct);
    Task<GameSnapshot> CaptureSnapshotAsync(GameExecutionContext context, CancellationToken ct);
    Task<GamePlan> BuildPlanAsync(GameExecutionContext context, GameGoal goal, GameSnapshot snapshot, CancellationToken ct);
    Task<GameActionResult> ExecuteActionAsync(GameExecutionContext context, PlannedGameAction action, CancellationToken ct);
    Task<RecoveryResult> RecoverAsync(GameExecutionContext context, RecoveryTrigger trigger, CancellationToken ct);
}
```

This contract is better than the current model because it makes four production behaviors explicit:

- bootstrap and launch
- snapshot and state detection
- planning
- execution and recovery

## Server Changes

The server must move from "job broker" to "farm authority".

### New Domain Entities

Add these to `src/Server/SparkFlow.Server.Domain`:

- `Farm`
- `FarmGoal`
- `FarmRun`
- `FarmSnapshot`
- `FarmActionHistory`
- `FarmLease`
- `LicensePlan`
- `LicenseSeat`
- `FarmScheduleWindow`
- `FarmAlert`

### Suggested C# Design

```csharp
namespace SparkFlow.Server.Domain.Farms;

public sealed class Farm
{
    public Guid FarmId { get; private set; }
    public Guid AgentId { get; private set; }
    public string ProfileId { get; private set; } = string.Empty;
    public string GameId { get; private set; } = "wao";
    public string DisplayName { get; private set; } = string.Empty;
    public FarmStatus Status { get; private set; }
    public FarmGoal ActiveGoal { get; private set; } = null!;
    public FarmSnapshot? LastSnapshot { get; private set; }
    public DateTimeOffset LastProgressAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void AttachGoal(FarmGoal goal, DateTimeOffset utcNow) { /* ... */ }
    public void MarkProgress(FarmSnapshot snapshot, DateTimeOffset utcNow) { /* ... */ }
    public void MarkBlocked(string reason, DateTimeOffset utcNow) { /* ... */ }
    public void Start(DateTimeOffset utcNow) { /* ... */ }
    public void Stop(DateTimeOffset utcNow) { /* ... */ }
}

public sealed class FarmGoal
{
    public Guid FarmGoalId { get; private set; }
    public GoalKind Kind { get; private set; }
    public string ParametersJson { get; private set; } = "{}";
    public GoalStatus Status { get; private set; }
    public int Priority { get; private set; }
}

public sealed class FarmSnapshot
{
    public Guid FarmSnapshotId { get; private set; }
    public Guid FarmId { get; private set; }
    public int CastleLevel { get; private set; }
    public long Food { get; private set; }
    public long Wood { get; private set; }
    public long Stone { get; private set; }
    public long Gold { get; private set; }
    public int MarchSlotsFree { get; private set; }
    public int TroopCount { get; private set; }
    public CityScreenState ScreenState { get; private set; }
    public bool TutorialActive { get; private set; }
    public string RawStateJson { get; private set; } = "{}";
    public DateTimeOffset CapturedAtUtc { get; private set; }
}
```

### New Application Use Cases

Add to `src/Server/SparkFlow.Server.Application`:

- `CreateFarmCommand`
- `UpdateFarmGoalCommand`
- `StartFarmCommand`
- `StopFarmCommand`
- `GetFarmDashboardQuery`
- `GetFarmTimelineQuery`
- `RecordFarmSnapshotCommand`
- `RecordFarmMetricCommand`
- `AcquireFarmWorkQuery`

### Scheduler

Add a farm scheduler instead of relying only on passive FIFO jobs.

Responsibilities:

- select the next farm that should run
- respect license limits
- respect agent availability
- respect lane capacity
- respect session windows
- requeue stalled farms
- boost farms blocked on short waits like building completion or troop return

Suggested service:

```csharp
public interface IFarmScheduler
{
    Task<FarmWorkLease?> AcquireAsync(Guid agentId, DateTimeOffset utcNow, CancellationToken ct);
}
```

### Metrics

Persist at least:

- action success rate
- recovery count per farm
- average time between snapshots
- average time to castle level
- mean retries per action
- emulator restart count
- disconnected minutes per farm

## Agent Changes

The agent should evolve from "execute one command" into "run one farm step safely".

### Core New Components

Add under `src/Agent/SparkFlow.Agent.Runtime`:

- `FarmExecutionWorker`
- `FarmExecutionContextFactory`
- `FarmStepLoop`
- `ActionExecutor`
- `RetryPolicyProvider`
- `RecoveryCoordinator`
- `AgentWatchdog`
- `BehaviorPolicy`
- `SnapshotPublisher`
- `ExecutionJournal`

### Suggested C# Design

```csharp
public sealed class FarmExecutionWorker
{
    private readonly IGameAutomationModule _module;
    private readonly IActionExecutor _executor;
    private readonly IRecoveryCoordinator _recovery;
    private readonly ISnapshotPublisher _snapshotPublisher;
    private readonly IBehaviorPolicy _behaviorPolicy;

    public async Task<FarmStepResult> RunStepAsync(FarmWorkLease lease, CancellationToken ct)
    {
        var context = await CreateContextAsync(lease, ct);
        await _module.EnsureReadyAsync(context, ct);

        var snapshot = await _module.CaptureSnapshotAsync(context, ct);
        var plan = await _module.BuildPlanAsync(context, lease.Goal, snapshot, ct);

        foreach (var action in plan.Actions)
        {
            await _behaviorPolicy.ApplyPreActionDelayAsync(action, ct);
            var result = await _executor.ExecuteAsync(context, action, ct);

            if (!result.Succeeded)
            {
                return await _recovery.HandleFailedActionAsync(context, action, result, ct);
            }
        }

        await _snapshotPublisher.PublishAsync(context, ct);
        return FarmStepResult.Succeeded();
    }
}
```

### Device And Emulator Layer

Keep ADB and emulator wrappers, but add a higher-level stable port:

```csharp
public interface IGameDevice
{
    Task EnsureOnlineAsync(CancellationToken ct);
    Task LaunchGameAsync(string packageName, CancellationToken ct);
    Task ForceStopGameAsync(string packageName, CancellationToken ct);
    Task<byte[]> CaptureScreenAsync(CancellationToken ct);
    Task TapAsync(int x, int y, CancellationToken ct);
    Task SwipeAsync(Point from, Point to, TimeSpan duration, CancellationToken ct);
    Task<string> DumpUiAsync(CancellationToken ct);
    Task RestartEmulatorAsync(CancellationToken ct);
}
```

This becomes the agent's stable automation primitive. The War and Order module should not know about raw `adb shell` strings.

### Watchdog

Add a watchdog that monitors:

- no screenshot progress for N seconds
- repeated action failures
- game not foregrounded
- ADB disconnected
- emulator process dead
- state capture stuck on same frame hash too long

Recovery order:

1. retry action
2. re-detect screen
3. close blocking dialog
4. relaunch game
5. reconnect ADB
6. restart emulator
7. mark farm blocked and report to server

## War And Order Module Changes

This is where most product value lives.

### Module Subsystems

Split the module into these folders:

- `Bootstrap`
- `Vision`
- `State`
- `Navigation`
- `Planning`
- `Actions`
- `Recovery`
- `Knowledge`

### Required Runtime Services

Add:

- `WarAndOrderBootstrapper`
- `WarAndOrderVisionService`
- `WarAndOrderStateReader`
- `WarAndOrderScreenClassifier`
- `WarAndOrderNavigator`
- `WarAndOrderGoalPlanner`
- `WarAndOrderActionExecutor`
- `WarAndOrderRecoveryService`
- `WarAndOrderKnowledgeBase`

### State Model

```csharp
public sealed record WarAndOrderSnapshot(
    int CastleLevel,
    ResourceLedger Resources,
    TroopLedger Troops,
    MarchLedger Marches,
    WarAndOrderScreen Screen,
    bool TutorialActive,
    bool HasBlockingDialog,
    IReadOnlyDictionary<string, string> RawSignals);

public sealed record ResourceLedger(long Food, long Wood, long Stone, long Gold);
public sealed record TroopLedger(int Infantry, int Cavalry, int Archer, int Siege, int Total);
public sealed record MarchLedger(int TotalSlots, int FreeSlots, int GatheringSlots);
```

### Screen Classification

At minimum classify:

- splash/loading
- login/account switch
- main city
- world map
- building details
- academy research
- barracks/stable/range/workshop
- quest or reward popup
- tutorial overlay
- connection lost dialog
- update required dialog
- unknown

### Castle 15 Goal Planner

The planner for MVP should use one fixed priority stack:

1. recover if blocked
2. finish tutorial if tutorial is active
3. claim free rewards if available
4. start castle prerequisite upgrade if possible
5. start castle upgrade if possible
6. start required support building upgrade if castle prereq missing
7. train troops if queues idle
8. send gather marches if resources are below threshold
9. wait until earliest queue completion

Suggested planner contract:

```csharp
public interface IWarAndOrderGoalPlanner
{
    Task<GamePlan> BuildAsync(GameGoal goal, WarAndOrderSnapshot snapshot, CancellationToken ct);
}
```

### Action Set For MVP

Implement these first:

- `LaunchGameAction`
- `DismissDialogAction`
- `ReturnToCityAction`
- `ClaimQuestRewardsAction`
- `ClaimMailRewardsAction`
- `OpenBuildingAction`
- `UpgradeBuildingAction`
- `TrainTroopsAction`
- `OpenMapAction`
- `SendGatherMarchAction`
- `WaitForQueueAction`
- `HandleTutorialAction`

### Detection Strategy

Do not start with heavy ML.

Use this layered approach:

1. frame hashing for loading and freeze detection
2. template matching for stable buttons and landmarks
3. OCR only for numeric values and building levels
4. UI XML dump when available
5. fallback coordinate maps per emulator resolution profile

That is simpler and more debuggable than a full CV-first stack.

### Knowledge Base

Add static data under `Knowledge`:

- building prerequisite table for castle levels
- troop building ids and training defaults
- common popup templates
- resource thresholds by castle target
- tutorial branch checkpoints

## Client Changes

The client should stop looking like a toolbox and start looking like an operator product.

### Replace Current UX With Four Main Surfaces

- `Setup`
- `Farms`
- `Farm Details`
- `Activity`

### Setup Wizard

Steps:

1. detect emulator
2. verify ADB
3. verify War and Order package
4. validate local license
5. connect to server
6. create first farm

### Farms Page

Each farm card should show:

- farm name
- device lane
- current goal
- castle level
- resources
- current action
- last progress time
- status badge
- start/stop button

### Farm Details Page

Show:

- live screenshot thumbnail
- latest snapshot values
- current queues
- planned next actions
- action timeline
- errors and recoveries
- goal editor

### Client ViewModels To Add

Under `src/Client/SparkFlow.Client.ViewModels`:

- `SetupWizardViewModel`
- `FarmsPageViewModel`
- `FarmCardViewModel`
- `FarmDetailsViewModel`
- `FarmGoalEditorViewModel`
- `FarmActivityPageViewModel`
- `LicenseStatusViewModel`

### Client API Surface

Add client-to-server contracts for:

- create farm
- update goal
- start or stop farm
- list farms
- get dashboard
- get activity stream
- get metrics summary
- validate license

## Packaging And Installer

### Deliverables

- desktop installer
- agent as Windows background service
- server local mode or hosted mode
- bundled ADB tools
- auto-update channel
- config bootstrap

### Practical Packaging Approach

MVP:

- Windows-only
- installer places desktop app and registers agent service
- embedded SQLite for single-node mode
- hosted server optional later

Production:

- desktop app plus background agent
- server deployable separately
- Postgres for hosted multi-user mode
- signed releases
- delta updates

## Reliability And Stability

### Required Production Behaviors

- idempotent retries for all actions
- persisted last-known snapshot
- persisted action journal per farm
- startup recovery after machine reboot
- emulator restart with cooldowns
- stale job reclamation
- screenshot-on-failure capture
- structured logs with farm id, action id, and agent id

### Logging Model

Every action should emit:

- farm id
- goal id
- agent id
- action name
- attempt number
- start timestamp
- end timestamp
- result
- screenshot path or frame hash
- recovery trigger if any

## Behavior Simulation And Session Control

Do not implement "ban evasion" as a hidden stealth subsystem.

Implement an explicit `BehaviorPolicy` for bounded human-like pacing and safer scheduling:

- randomized delay bands per action type
- short rest windows between sessions
- lane staggering across farms
- capped active hours per day
- no perfectly periodic loops
- occasional recheck or noop navigation before next major action

This should be operator-configurable and visible in logs.

## Licensing And Monetization

The local licensing library is useful, but enforcement must become server-authoritative.

### Server-Side License Model

Add:

- `LicensePlan`
- `LicenseSubscription`
- `LicenseSeat`
- `LicenseUsageSnapshot`

Enforce:

- max farms
- max concurrent running farms
- feature flags
- trial expiration
- agent binding rules

### Practical Plans

- `Trial`: 1 farm, local-only, limited session hours
- `Solo`: 3 farms
- `Pro`: 10 farms
- `Studio`: 25+ farms and hosted server support

### Enforcement Points

- when creating farms
- when starting farms
- when acquiring work leases
- when assigning farms to agents

## Testing Strategy

### Unit Tests

Add tests for:

- goal planner decisions
- prerequisite resolution
- retry and recovery policies
- scheduler priority rules
- license enforcement

### Integration Tests

Add tests for:

- agent register, poll, execute, report
- emulator start and reconnect flow
- screenshot capture and state parser flow
- farm creation to first snapshot

### Simulation Tests

Create a fake device harness that can replay scripted War and Order screens:

- building available
- resources low
- troops idle
- connection lost
- tutorial overlay
- crash and restart

This lets us validate planner and recovery logic without requiring real game sessions on every CI run.

### Chaos Tests

Inject:

- ADB disconnect
- emulator freeze
- HTTP timeout
- stale job lease
- invalid screenshot
- duplicate reward popup

### Acceptance Metrics

- castle 15 success rate
- median time to castle 15
- mean recoveries per hour
- farm uptime
- failed action rate
- blocked farm rate

## Implementation Roadmap

## Phase 0: Stabilize Architecture

- unify module contracts
- choose one agent execution model
- stop mixing placeholder module entry points
- define farm domain model
- isolate legacy client dependencies from new farm features

Exit criteria:

- one authoritative module contract
- one farm work lease flow
- one typed payload contract

## Phase 1: Castle 15 MVP Vertical Slice

- farm CRUD on server
- goal `CastleLevelTargetGoal`
- one farm dashboard in client
- typed agent farm worker
- game bootstrap, screen classification, basic snapshot capture
- implement upgrade, train, gather, claim, tutorial
- restart and reconnect recovery

Exit criteria:

- one farm can run from client start button to repeated autonomous progress

## Phase 2: Multi-Farm And Observability

- scheduler
- farm prioritization
- per-farm metrics
- screenshot and event timeline
- watchdog and stuck-state recovery

Exit criteria:

- multiple farms can share agent capacity without starving each other

## Phase 3: Productization

- setup wizard
- installer
- agent service registration
- config bootstrap
- update channel
- license activation flow

Exit criteria:

- new operator setup under 10 minutes on a clean machine

## Phase 4: Production Hardening

- full action journal
- chaos tests
- session control policy
- fleet metrics
- hosted server deployment path

Exit criteria:

- stable multi-hour unattended runs with automatic recovery

## Prioritized Backlog

### MVP First

1. Unify game module contracts
2. Add `Farm`, `FarmGoal`, and `FarmSnapshot` server entities
3. Replace string module execution with typed farm work execution
4. Build War and Order screen classifier
5. Implement `CaptureSnapshotAsync`
6. Implement castle prerequisite planner
7. Implement `UpgradeBuildingAction`
8. Implement `TrainTroopsAction`
9. Implement `SendGatherMarchAction`
10. Implement recovery loop and watchdog
11. Build Farms page and Start/Stop UX
12. Add end-to-end integration test for one farm run

### Production Next

1. License enforcement on start and schedule
2. Session windows and pacing policy
3. Installer and service registration
4. Auto-update flow
5. Metrics dashboards
6. Chaos suite
7. Hosted server deployment model

## Key Risks And Mitigations

### Risk: Contract Split Causes Rework Everywhere

Mitigation:

- fix contract unification before adding new module functionality
- do not build more code on top of the current dual interface state

### Risk: Vision Layer Is Too Brittle

Mitigation:

- use layered detection, not one technique
- save failure screenshots
- keep emulator resolution profiles explicit
- add replayable fake-screen tests

### Risk: Legacy Client Dependencies Slow Delivery

Mitigation:

- build new farm features in new view models and server APIs
- keep all new farm work inside the modern `src/*` boundaries
- do not reintroduce a side bridge while the farm product path evolves

### Risk: Scheduler Becomes Too Smart Too Early

Mitigation:

- start with priority plus cooldown plus lane capacity
- avoid distributed systems complexity in MVP

### Risk: Multi-Farm Stability Collapses Under Shared Emulators

Mitigation:

- one lane equals one active device session
- explicit capacity rules
- isolate emulator restart impact to the affected lane

### Risk: Licensing Is Enforced Only Locally

Mitigation:

- make server the source of truth for running farm count
- local license library remains a validation helper, not the primary authority

## Definition Of Done

The product is ready when all of these are true:

- a user can install the product and create a farm in under 10 minutes
- `Castle Level 15` can complete without manual intervention on supported setups
- the system can run for hours and recover from common failures automatically
- multiple farms can run with predictable scheduling and visibility
- licensing limits are enforced server-side
- operators can see what happened, what is happening, and what will happen next

## Recommended First Sprint

If the team wants the highest-value first sprint, do this exact slice:

1. unify the game module contract
2. add `Farm`, `FarmGoal`, `FarmSnapshot`, and `FarmStatus` to server domain and persistence
3. add `CreateFarm`, `StartFarm`, `StopFarm`, and `GetFarmDashboard` APIs
4. replace `RuntimeOrchestrator` path with typed `FarmExecutionWorker`
5. implement `WarAndOrderBootstrapper`, `WarAndOrderScreenClassifier`, and `WarAndOrderStateReader`
6. build the client Farms page with one goal: `Reach Castle Level 15`
7. add one integration test that exercises register -> acquire work -> execute step -> report snapshot

That sprint does not finish the whole product, but it creates the irreversible backbone for everything else.
