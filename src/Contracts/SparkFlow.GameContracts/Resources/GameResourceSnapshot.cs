// -----------------------------------------------------------------------------
// File: GameResourceSnapshot.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Resources/GameResourceSnapshot.cs
// Summary:
//   Implements the GameResourceSnapshot component.
//
// Responsibilities:
//   - Provide the implementation for GameResourceSnapshot
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;

namespace GameContracts.Resources;

public sealed class GameResourceSnapshot
{
    public Dictionary<GameResourceType, long> Values { get; init; } = new();
}