// -----------------------------------------------------------------------------
// File: SettingsStoreIntegrationTests.cs
// Path: ./tests/SparkFlow.Agent.UnitTests/SettingsStoreIntegrationTests.cs
// Summary:
//   Verifies the unified settings infrastructure used across SparkFlow apps.
//
// Responsibilities:
//   - Validate corrupt file recovery for the file-backed app settings provider
//   - Validate generic JSON file persistence used by admin and agent local state
//   - Protect the new settings layer against regression during further migration
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SettingsStore.Providers;
using SettingsStore.Stores;
using Xunit;

namespace SparkFlow.Agent.UnitTests;

public sealed class SettingsStoreIntegrationTests
{
    [Fact]
    public async Task FileSettingsProvider_LoadAsync_WithCorruptPrimary_CompletesAndRecoversDefaults()
    {
        var directory = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "sparkflow-settings-tests",
            Guid.NewGuid().ToString("N"));
        var path = System.IO.Path.Combine(directory, "app-settings.json");

        Directory.CreateDirectory(directory);
        await File.WriteAllTextAsync(path, "{ this is not valid json");

        try
        {
            var provider = new FileSettingsProvider(path);
            var loadTask = provider.LoadAsync();
            var completedTask = await Task.WhenAny(loadTask, Task.Delay(TimeSpan.FromSeconds(5)));

            Assert.Same(loadTask, completedTask);

            var settings = await loadTask;

            Assert.Equal(1280, settings.SizeWidth);
            Assert.Equal(720, settings.SizeHeight);
            Assert.True(File.Exists(path));
            Assert.Contains(
                Directory.GetFiles(directory),
                static file => Path.GetFileName(file).Contains(".corrupt_", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public async Task JsonFileStore_SaveAsync_AndTryLoadAsync_RoundTripsDocument()
    {
        var directory = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "sparkflow-json-store-tests",
            Guid.NewGuid().ToString("N"));
        var path = System.IO.Path.Combine(directory, "admin-window.json");

        try
        {
            var store = new JsonFileStore<TestDocument>(path);
            var expected = new TestDocument
            {
                Name = "admin-window",
                Width = 1440,
                Height = 900
            };

            await store.SaveAsync(expected);
            var actual = await store.TryLoadAsync();

            Assert.NotNull(actual);
            Assert.Equal(expected.Name, actual!.Name);
            Assert.Equal(expected.Width, actual.Width);
            Assert.Equal(expected.Height, actual.Height);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    private sealed class TestDocument
    {
        public string Name { get; set; } = string.Empty;

        public int Width { get; set; }

        public int Height { get; set; }
    }
}
