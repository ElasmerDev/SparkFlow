// -----------------------------------------------------------------------------
// File: NotificationHubTests.cs
// Path: ./tests/SparkFlow.Client.UI.Tests/NotificationHubTests.cs
// Summary:
//   Verifies compatibility behavior for the unified SparkFlow notification flow.
//
// Responsibilities:
//   - Ensure the legacy NotificationHub can forward into the unified service path
//   - Protect the duration normalization used by notification callers
//
// Notes:
//   - Keeps the legacy bridge covered while the codebase is still being migrated
// -----------------------------------------------------------------------------
extern alias ModernUtilities;

using Xunit;
using NotificationHub = ModernUtilities::SparkFlow.External.Utilities.Notifications.NotificationHub;
using NotificationItem = ModernUtilities::SparkFlow.External.Utilities.Notifications.NotificationItem;
using NotificationType = ModernUtilities::SparkFlow.External.Utilities.Notifications.NotificationType;

namespace SparkFlow.Client.UI.Tests;

public sealed class NotificationHubTests
{
    [Fact]
    public void Show_ForwardsToConfiguredForwarder()
    {
        var hub = NotificationHub.Instance;
        NotificationItem? capturedItem = null;
        var capturedDuration = 0;

        try
        {
            hub.SetForwarder((item, durationMs) =>
            {
                capturedItem = item;
                capturedDuration = durationMs;
            });

            hub.Show("Accounts", "Bridge active", NotificationType.Warning, 200);

            Assert.NotNull(capturedItem);
            Assert.Equal("Accounts", capturedItem!.Title);
            Assert.Equal("Bridge active", capturedItem.Message);
            Assert.Equal(NotificationType.Warning, capturedItem.Type);
            Assert.Equal(500, capturedDuration);
        }
        finally
        {
            hub.SetForwarder(null);
        }
    }
}
