// -----------------------------------------------------------------------------
// File: IEmulatorController.cs
// Path: ./src/Modules/WarAndOrder/WarAndOrder.Module/Ports/IEmulatorController.cs
// Summary:
//   Defines the IEmulatorController contract.
//
// Responsibilities:
//   - Describe the contract exposed by IEmulatorController
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameModules.WarAndOrder.Ports;

/// <summary>
/// Optional port if you want the module to request emulator-level actions.
/// If you already handle emulator lifecycle in Core, you can ignore this.
/// </summary>
public interface IEmulatorController
{
    Task<bool> EnsureInstanceRunningAsync(string emulatorInstanceId, CancellationToken ct);
    Task<string> ResolveDeviceIdAsync(string emulatorInstanceId, CancellationToken ct);
}