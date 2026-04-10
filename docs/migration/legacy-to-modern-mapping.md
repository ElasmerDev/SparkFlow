# Legacy Migration Completion

## Status

As of `2026-04-07`, the repository no longer contains live project references from `src/*` or `tests/*` into the removed legacy tree.

The final runtime pieces that previously existed only in the imported legacy code were re-homed into:

- `src/Agent/SparkFlow.Agent.Infrastructure/Services/Game`
- `src/Agent/SparkFlow.Agent.Infrastructure/Services/Health`
- `src/Agent/SparkFlow.Agent.Infrastructure/Services/Settings`
- `src/Shared/SparkFlow.Shared.Configuration`
- `src/Client/SparkFlow.Client.Desktop`
- `src/Client/SparkFlow.Client.ViewModels`
- `src/Agent/SparkFlow.Agent.Runtime`
- `src/Agent/SparkFlow.Agent.WorkerService`

## Final Mapping

| Legacy Area | Modern Home |
| --- | --- |
| `Libraries/AdbLib` | `src/External/SparkFlow.External.Adb` |
| `Libraries/DeviceBindingLib` | `src/External/SparkFlow.External.DeviceBinding` |
| `Libraries/EmulatorLib` | `src/External/SparkFlow.External.Emulator` |
| `Libraries/GameContracts` | `src/Contracts/SparkFlow.GameContracts` |
| `Libraries/GameModules/WarAndOrder` | `src/Modules/WarAndOrder/WarAndOrder.Module` |
| `Libraries/LicenseLib` | `src/External/SparkFlow.External.Licensing` |
| `Libraries/SettingsStore` | `src/External/SparkFlow.External.Settings` |
| `Libraries/UtiliLib` | `src/External/SparkFlow.External.Utilities` |
| `SparkFlow/SparkFlow.Abstractions` | `src/Client/SparkFlow.Client.Contracts`, `src/Agent/SparkFlow.Agent.Contracts`, `src/Shared/*`, `src/Contracts/SparkFlow.GameContracts` |
| `SparkFlow/SparkFlow.Bootstrap` | `src/Shared/SparkFlow.Shared.Configuration`, `src/Shared/SparkFlow.Shared.Logging`, startup code in `src/Client/*`, `src/Agent/*`, and `src/Server/*` |
| `SparkFlow/SparkFlow.Domain` | `src/Client/SparkFlow.Client.Contracts`, `src/Agent/SparkFlow.Agent.Contracts`, `src/Server/SparkFlow.Server.Domain` |
| `SparkFlow/SparkFlow.Engine` | `src/Agent/SparkFlow.Agent.Runtime`, `src/Agent/SparkFlow.Agent.WorkerService`, `src/Modules/*` |
| `SparkFlow/SparkFlow.Infrastructure` | `src/Agent/SparkFlow.Agent.Infrastructure`, `src/Infrastructure/SparkFlow.Infrastructure.Messaging`, `src/Server/SparkFlow.Server.Infrastructure` |
| `SparkFlow/SparkFlow.UI` | `src/Client/SparkFlow.Client.Desktop`, `src/Client/SparkFlow.Client.Views`, `src/Client/SparkFlow.Client.ViewModels`, `src/Client/SparkFlow.Client.Contracts` |

## Completion Criteria

The migration is considered complete because all of the following are now true:

1. No active `ProjectReference` under `src/*` or `tests/*` points to the legacy tree.
2. No legacy aliases remain in the active source tree.
3. Client, agent, and shared startup paths resolve through modern project references only.
4. The imported legacy folder is no longer required for composition of the running application.

## Remaining Note

Build verification is currently blocked by the local .NET SDK installation on this machine, which fails before project compilation begins. That environment issue is separate from the legacy removal itself.
