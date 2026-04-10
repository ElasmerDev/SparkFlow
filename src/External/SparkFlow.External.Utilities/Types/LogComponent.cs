// -----------------------------------------------------------------------------
// File: LogComponent.cs
// Path: ./src/External/SparkFlow.External.Utilities/Types/LogComponent.cs
// Summary:
//   Defines the LogComponent enumeration.
//
// Responsibilities:
//   - Provide the named values exposed by LogComponent
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Types;

public enum LogComponent
{
    System,
    Api,
    Runner,
    Adb,
    Emulator,
    Health,
    Ui,
    Game,
    Notification,
    Network,
    Script,
    Hint,
    Unknown
}