namespace SparkFlow.Shared.Logging.Options;

internal sealed class ApplicationOptions
{
    public const string SectionName = "Application";

    public string ApplicationName { get; set; } = "SparkFlow";

    public string EnvironmentName { get; set; } = "Development";

    public string? InstanceName { get; set; }
}
