// -----------------------------------------------------------------------------
// File: AgentIdentityState.cs
// Path: ./src/Agent/SparkFlow.Agent.Infrastructure/AgentIdentityState.cs
// Summary:
//   Defines the AgentIdentityState data model.
//
// Responsibilities:
//   - Provide the implementation for AgentIdentityState
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Agent.Infrastructure;

public sealed record AgentIdentityState
{
    public string InstallationId { get; init; } = string.Empty;

    public string MachineFingerprint { get; init; } = string.Empty;

    public string ProtocolVersion { get; init; } = string.Empty;

    public string DisplayName { get; init; } = string.Empty;

    public string HostName { get; init; } = string.Empty;

    public Guid? AgentId { get; init; }

    public string? WorkerAuthToken { get; init; }

    public AgentIdentityState WithRegistration(Guid agentId, string workerAuthToken)
    {
        return this with
        {
            AgentId = agentId,
            WorkerAuthToken = workerAuthToken
        };
    }

    public AgentIdentityState WithoutRegistration()
    {
        return this with
        {
            AgentId = null,
            WorkerAuthToken = null
        };
    }
}
