namespace SparkFlow.Client.Contracts;

public sealed class AppDialogResult
{
    public bool IsAccepted { get; init; }
    public bool IsCanceled { get; init; }
    public string? Value { get; init; }

    public static AppDialogResult Closed => new()
    {
        IsAccepted = false,
        IsCanceled = true,
        Value = null
    };

    public static AppDialogResult Primary => new()
    {
        IsAccepted = true,
        IsCanceled = false,
        Value = null
    };

    public static AppDialogResult Secondary => new()
    {
        IsAccepted = false,
        IsCanceled = true,
        Value = null
    };
}
