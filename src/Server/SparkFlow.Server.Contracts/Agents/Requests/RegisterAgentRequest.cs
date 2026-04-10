// -----------------------------------------------------------------------------
// File: RegisterAgentRequest.cs
// Path: ./src/Server/SparkFlow.Server.Contracts/Agents/Requests/RegisterAgentRequest.cs
// Summary:
//   Implements the RegisterAgentRequest component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentRequest
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
namespace SparkFlow.Server.Contracts.Agents.Requests;

public sealed class RegisterAgentRequest
{
	public string InstallationId { get; set; } = string.Empty;

	public string MachineFingerprint { get; set; } = string.Empty;

	public string ProtocolVersion { get; set; } = string.Empty;

	public string DisplayName { get; set; } = string.Empty;

	public string HostName { get; set; } = string.Empty;
}
