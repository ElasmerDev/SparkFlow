// -----------------------------------------------------------------------------
// File: GameHealthSeverity.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Health/GameHealthSeverity.cs
// Summary:
//   Defines the GameHealthSeverity enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by GameHealthSeverity
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Health;

/// <summary>
/// Severity level for game-specific health issues.
/// Keep it aligned with Core health concepts (Blocker/Warning/Info).
/// </summary>
public enum GameHealthSeverity
{
    Info = 0,
    Warning = 1,
    Blocker = 2
}