// -----------------------------------------------------------------------------
// File: LocalIdentityStoreTests.cs
// Path: ./tests/SparkFlow.Agent.UnitTests/LocalIdentityStoreTests.cs
// Summary:
//   Implements the LocalIdentityStoreTests component.
//
// Responsibilities:
//   - Provide the implementation for LocalIdentityStoreTests
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using SparkFlow.Agent.Infrastructure;
using Xunit;

namespace SparkFlow.Agent.UnitTests;

public sealed class LocalIdentityStoreTests
{
    [Fact]
    public async Task SaveAsync_AndLoadAsync_RoundTripIdentityState()
    {
        var path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "sparkflow-agent-tests",
            $"{Guid.NewGuid():N}.json");

        try
        {
            var store = new LocalIdentityStore(path);
            var expected = new AgentIdentityState
            {
                InstallationId = "agent-1",
                MachineFingerprint = "machine-1",
                ProtocolVersion = "1.0.0",
                DisplayName = "Agent One",
                HostName = "host-1",
                AgentId = Guid.NewGuid(),
                WorkerAuthToken = "token-1"
            };

            await store.SaveAsync(expected);
            var actual = await store.LoadAsync();

            Assert.NotNull(actual);
            Assert.Equal(expected, actual);
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            var directory = System.IO.Path.GetDirectoryName(path);

            if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}
