// -----------------------------------------------------------------------------
// File: SukiAppNotificationService.cs
// Path: ./src/Client/SparkFlow.Client.Desktop/Services/Notifications/SukiAppNotificationService.cs
// Summary:
//   Renders SparkFlow notifications through the Suki toast host.
//
// Responsibilities:
//   - Convert shared notification requests into Suki toasts
//   - Keep all client notification rendering in one place
//   - Normalize durations and severity styling consistently
//
// Notes:
//   - This is the primary notification renderer for the client shell
// -----------------------------------------------------------------------------
using Avalonia.Controls.Notifications;
using Avalonia.Threading;
using SparkFlow.Shared.Core.Notifications;
using SukiUI.Toasts;

namespace SparkFlow.Client.Desktop.Services.Notifications;

public sealed class SukiAppNotificationService : IAppNotificationService
{
    private readonly ISukiToastManager _toastManager;

    public SukiAppNotificationService(ISukiToastManager toastManager)
    {
        _toastManager = toastManager ?? throw new ArgumentNullException(nameof(toastManager));
    }

    public void Show(AppNotificationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var durationMs = Math.Max(500, request.DurationMs);

        Dispatcher.UIThread.Post(() =>
        {
            try
            {
                _toastManager.CreateToast()
                    .OfType(MapSeverity(request.Severity))
                    .WithTitle(string.IsNullOrWhiteSpace(request.Title) ? "SparkFlow" : request.Title.Trim())
                    .WithContent(request.Message?.Trim() ?? string.Empty)
                    .Dismiss().After(TimeSpan.FromMilliseconds(durationMs))
                    .Dismiss().ByClicking()
                    .Queue();
            }
            catch
            {
            }
        });
    }

    public void ShowInfo(string title, string message, int durationMs = 4000)
        => Show(new AppNotificationRequest(title, message, AppNotificationSeverity.Information, durationMs));

    public void ShowSuccess(string title, string message, int durationMs = 4000)
        => Show(new AppNotificationRequest(title, message, AppNotificationSeverity.Success, durationMs));

    public void ShowWarning(string title, string message, int durationMs = 4000)
        => Show(new AppNotificationRequest(title, message, AppNotificationSeverity.Warning, durationMs));

    public void ShowError(string title, string message, int durationMs = 4000)
        => Show(new AppNotificationRequest(title, message, AppNotificationSeverity.Error, durationMs));

    private static NotificationType MapSeverity(AppNotificationSeverity severity)
        => severity switch
        {
            AppNotificationSeverity.Success => NotificationType.Success,
            AppNotificationSeverity.Warning => NotificationType.Warning,
            AppNotificationSeverity.Error => NotificationType.Error,
            _ => NotificationType.Information
        };
}
