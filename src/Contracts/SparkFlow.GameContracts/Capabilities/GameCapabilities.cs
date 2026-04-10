// -----------------------------------------------------------------------------
// File: GameCapabilities.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Capabilities/GameCapabilities.cs
// Summary:
//   Implements the GameCapabilities component.
//
// Responsibilities:
//   - Provide the implementation for GameCapabilities
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Capabilities;

public sealed class GameCapabilities
{
    public bool SupportsMultiAccounts { get; init; }
    public bool SupportsBackgroundRun { get; init; }
    public bool SupportsHealthFixes { get; init; }
}