// -----------------------------------------------------------------------------
// File: NullAppNotificationService.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Notifications/NullAppNotificationService.cs
// Summary:
//   Provides a no-op notification service for tests and non-UI execution paths.
//
// Responsibilities:
//   - Let view models depend on the shared notification contract safely
//   - Avoid forcing UI notification infrastructure into sample and test flows
//
// Notes:
//   - Used as the default fallback when a real renderer is unavailable
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Core.Notifications;

public sealed class NullAppNotificationService : IAppNotificationService
{
    public static NullAppNotificationService Instance { get; } = new();

    private NullAppNotificationService()
    {
    }

    public void Show(AppNotificationRequest request)
    {
    }

    public void ShowInfo(string title, string message, int durationMs = 4000)
    {
    }

    public void ShowSuccess(string title, string message, int durationMs = 4000)
    {
    }

    public void ShowWarning(string title, string message, int durationMs = 4000)
    {
    }

    public void ShowError(string title, string message, int durationMs = 4000)
    {
    }
}
