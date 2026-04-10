// -----------------------------------------------------------------------------
// File: GameHealthIssue.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Health/GameHealthIssue.cs
// Summary:
//   Defines the GameHealthIssue data model.
//
// Responsibilities:
//   - Provide the implementation for GameHealthIssue
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Health;

public sealed record GameHealthIssue(
    string Id,
    GameHealthSeverity Severity,
    string Title,
    string Details,
    bool CanAutoFix = false
);