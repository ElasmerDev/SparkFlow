namespace SparkFlow.Shared.Logging.Options;

internal sealed class LoggingOptions
{
    public const string SectionName = "Logging";

    public string MinimumLevel { get; set; } = "Information";

    public string LogDirectory { get; set; } = "logs";

    public string RollingInterval { get; set; } = "Day";

    public int RetainedFileCountLimit { get; set; } = 30;

    public bool WriteToConsole { get; set; } = true;

    public bool WriteToDebug { get; set; } = true;

    public bool WriteToFile { get; set; } = true;
}
