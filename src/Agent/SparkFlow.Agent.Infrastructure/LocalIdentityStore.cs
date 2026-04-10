// -----------------------------------------------------------------------------
// File: LocalIdentityStore.cs
// Path: ./src/Agent/SparkFlow.Agent.Infrastructure/LocalIdentityStore.cs
// Summary:
//   Implements the LocalIdentityStore component.
//
// Responsibilities:
//   - Provide the implementation for LocalIdentityStore
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using SettingsStore.Paths;
using SettingsStore.Stores;

namespace SparkFlow.Agent.Infrastructure;

public sealed class LocalIdentityStore
{
	private readonly JsonFileStore<AgentIdentityState> _store;

	public string Path { get; }

	public LocalIdentityStore(string? path = null)
	{
		Path = string.IsNullOrWhiteSpace(path)
			? SettingsPaths.GetLocalApplicationDataFile("SparkFlow", "Agent", "agent.identity.json")
			: path;

		_store = new JsonFileStore<AgentIdentityState>(Path);
	}

	public async Task<AgentIdentityState?> LoadAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return await _store.TryLoadAsync(cancellationToken);
	}

	public async Task SaveAsync(AgentIdentityState state, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _store.SaveAsync(state, cancellationToken);
	}
}
