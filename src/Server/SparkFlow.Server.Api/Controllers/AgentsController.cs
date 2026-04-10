// -----------------------------------------------------------------------------
// File: AgentsController.cs
// Path: ./src/Server/SparkFlow.Server.Api/Controllers/AgentsController.cs
// Summary:
//   Implements the AgentsController component.
//
// Responsibilities:
//   - Provide the implementation for AgentsController
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SparkFlow.Server.Api.Extensions;
using SparkFlow.Server.Application;
using SparkFlow.Server.Application.Agents.Commands.Heartbeat;
using SparkFlow.Server.Application.Agents.Commands.RegisterAgent;
using SparkFlow.Server.Contracts.Agents.Requests;

namespace SparkFlow.Server.Api.Controllers;

[ApiController]
[Route("api/agents")]
public sealed class AgentsController : ControllerBase
{
	[HttpPost("register")]
	public async Task<IActionResult> Register([FromBody] RegisterAgentRequest request, [FromServices] ISender sender, CancellationToken cancellationToken)
	{
		RegisterAgentCommand command = new RegisterAgentCommand(request.InstallationId, request.MachineFingerprint, request.ProtocolVersion, request.DisplayName, request.HostName);
		return (await sender.Send(command, cancellationToken)).ToActionResult(this);
	}

	[HttpPost("heartbeat")]
	public async Task<IActionResult> Heartbeat([FromBody] HeartbeatRequest request, [FromServices] ISender sender, CancellationToken cancellationToken)
	{
		HeartbeatCommand command = new HeartbeatCommand(request.WorkerAuthToken);
		return (await sender.Send(command, cancellationToken)).ToActionResult(this);
	}

	[HttpGet]
	public async Task<IActionResult> GetAgents([FromServices] GetAgentsUseCase useCase, CancellationToken cancellationToken)
	{
		return (await useCase.ExecuteAsync(cancellationToken)).ToActionResult(this);
	}
}
