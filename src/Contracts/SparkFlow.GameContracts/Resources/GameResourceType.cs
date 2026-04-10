// -----------------------------------------------------------------------------
// File: GameResourceType.cs
// Path: ./src/Contracts/SparkFlow.GameContracts/Resources/GameResourceType.cs
// Summary:
//   Defines the GameResourceType enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by GameResourceType
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace GameContracts.Resources;

public enum GameResourceType
{
    Unknown = 0,
    Food,
    Wood,
    Stone,
    Gold
}