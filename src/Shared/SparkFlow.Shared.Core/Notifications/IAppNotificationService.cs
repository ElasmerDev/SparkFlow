// -----------------------------------------------------------------------------
// File: IAppNotificationService.cs
// Path: ./src/Shared/SparkFlow.Shared.Core/Notifications/IAppNotificationService.cs
// Summary:
//   Defines the shared notification service contract for SparkFlow UI hosts.
//
// Responsibilities:
//   - Expose a single notification surface to view models and legacy bridges
//   - Allow hosts to choose their rendering technology independently
//
// Notes:
//   - Implemented by desktop hosts such as the client and admin shells
// -----------------------------------------------------------------------------
namespace SparkFlow.Shared.Core.Notifications;

public interface IAppNotificationService
{
    void Show(AppNotificationRequest request);

    void ShowInfo(string title, string message, int durationMs = 4000);

    void ShowSuccess(string title, string message, int durationMs = 4000);

    void ShowWarning(string title, string message, int durationMs = 4000);

    void ShowError(string title, string message, int durationMs = 4000);
}
