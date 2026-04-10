// -----------------------------------------------------------------------------
// File: GameContext.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Common/GameContext.cs
// Summary:
//   Implements the GameContext component.
//
// Responsibilities:
//   - Provide the implementation for GameContext
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Common;

public sealed class GameContext
{
    public string ProfileId { get; init; } = string.Empty;
    public string GameId { get; init; } = string.Empty;

    // ✅ Needed by some game modules (detector/shutdown) when no emulator controller is provided.
    // We pass ADB serial here (e.g. "emulator-5554").
    public string? DeviceId { get; init; }
}