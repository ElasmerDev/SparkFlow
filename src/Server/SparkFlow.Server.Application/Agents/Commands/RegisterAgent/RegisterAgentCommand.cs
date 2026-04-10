// -----------------------------------------------------------------------------
// File: RegisterAgentCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/RegisterAgent/RegisterAgentCommand.cs
// Summary:
//   Implements the RegisterAgentCommand component.
//
// Responsibilities:
//   - Provide the implementation for RegisterAgentCommand
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Agents.Commands.RegisterAgent;

public sealed class RegisterAgentCommand : IRequest<ServiceResult<RegisterAgentResponse>>, IBaseRequest
{
	public string InstallationId { get; }

	public string MachineFingerprint { get; }

	public string ProtocolVersion { get; }

	public string DisplayName { get; }

	public string HostName { get; }

	public RegisterAgentCommand(string installationId, string machineFingerprint, string protocolVersion, string displayName, string hostName)
	{
		InstallationId = installationId;
		MachineFingerprint = machineFingerprint;
		ProtocolVersion = protocolVersion;
		DisplayName = displayName;
		HostName = hostName;
	}
}
