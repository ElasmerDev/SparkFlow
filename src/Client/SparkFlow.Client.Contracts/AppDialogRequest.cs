namespace SparkFlow.Client.Contracts;

public sealed class AppDialogRequest
{
    public AppDialogKind Kind { get; init; } = AppDialogKind.Info;

    public string Title { get; init; } = string.Empty;
    public string Body { get; init; } = string.Empty;

    public string YesText { get; init; } = "Yes";
    public string NoText { get; init; } = "No";

    public string? CustomKey { get; init; }

    public Dictionary<string, object?> Payload { get; init; } = new();
}
