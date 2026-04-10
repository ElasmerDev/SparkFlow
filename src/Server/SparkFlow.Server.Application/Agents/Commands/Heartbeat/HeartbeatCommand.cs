// -----------------------------------------------------------------------------
// File: HeartbeatCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Agents/Commands/Heartbeat/HeartbeatCommand.cs
// Summary:
//   Implements the HeartbeatCommand component.
//
// Responsibilities:
//   - Provide the implementation for HeartbeatCommand
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Agents.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Agents.Commands.Heartbeat;

public sealed class HeartbeatCommand : IRequest<ServiceResult<HeartbeatResponse>>, IBaseRequest
{
	public string WorkerAuthToken { get; }

	public HeartbeatCommand(string workerAuthToken)
	{
		WorkerAuthToken = workerAuthToken;
	}
}
