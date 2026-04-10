// -----------------------------------------------------------------------------
// File: AgentAuthenticationDefaults.cs
// Path: ./src/Server/SparkFlow.Server.Api/Infrastructure/Authentication/AgentAuthenticationDefaults.cs
// Summary:
//   Implements the AgentAuthenticationDefaults component.
//
// Responsibilities:
//   - Provide the implementation for AgentAuthenticationDefaults
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Api.Infrastructure.Authentication;

public static class AgentAuthenticationDefaults
{
    public const string Scheme = SchemeName;
    public const string SchemeName = "AgentBearer";
    public const string RuntimePolicyName = "AgentRuntime";
    public const string AgentIdClaimType = "sparkflow_agent_id";
    public const string InstallationIdClaimType = "sparkflow_installation_id";
    public const string AdminStateClaimType = "sparkflow_admin_state";
    public const string TrustStateClaimType = "sparkflow_trust_state";
}
