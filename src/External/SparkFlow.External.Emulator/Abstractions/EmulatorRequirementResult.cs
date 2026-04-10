// -----------------------------------------------------------------------------
// File: EmulatorRequirementResult.cs
// Path: ./src/External/SparkFlow.External.Emulator/Abstractions/EmulatorRequirementResult.cs
// Summary:
//   Defines the EmulatorRequirementResult data model.
//
// Responsibilities:
//   - Provide the implementation for EmulatorRequirementResult
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Emulator.Abstractions;

public sealed record EmulatorRequirementResult(
    bool IsOk,
    string Title,
    string Message,
    IReadOnlyList<string> FixSteps
)
{
    public static EmulatorRequirementResult Ok(
        string title = "OK",
        string message = "All emulator requirements are satisfied.")
        => new(true, title, message, Array.Empty<string>());

    public static EmulatorRequirementResult Blocked(
        string title,
        string message,
        params string[] steps)
        => new(false, title, message, steps);
}
