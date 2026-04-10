// -----------------------------------------------------------------------------
// File: ScheduledJob.cs
// Path: ./src/External/SparkFlow.External.Utilities/Models/ScheduledJob.cs
// Summary:
//   Implements the ScheduledJob component.
//
// Responsibilities:
//   - Provide the implementation for ScheduledJob
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.External.Utilities.Models;

/// <summary>
/// Represents a scheduled job with an action to run at specific intervals.
/// </summary>
public class ScheduledJob
{
    public string Name { get; set; }
    public Action Action { get; set; }
    public TimeSpan Interval { get; set; }
    public bool RunOnStart { get; set; }
    public bool PrintToLog { get; set; }

    public override string ToString() => Name;

    public ScheduledJob()
    {
        Name = string.Empty;
        Action = () => { };
        Interval = TimeSpan.Zero;
        RunOnStart = false;
        PrintToLog = false;
    }
}