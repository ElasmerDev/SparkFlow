// -----------------------------------------------------------------------------
// File: FarmsController.cs
// Path: ./src/Server/SparkFlow.Server.Api/Controllers/FarmsController.cs
// Summary:
//   HTTP endpoints for creating, controlling, and monitoring farms.
// -----------------------------------------------------------------------------
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SparkFlow.Server.Api.Extensions;
using SparkFlow.Server.Application.Farms.Commands.CreateFarm;
using SparkFlow.Server.Application.Farms.Commands.RecordFarmSnapshot;
using SparkFlow.Server.Application.Farms.Commands.StartFarm;
using SparkFlow.Server.Application.Farms.Commands.StopFarm;
using SparkFlow.Server.Application.Farms.Commands.UpdateFarmGoal;
using SparkFlow.Server.Application.Farms.Queries.GetFarmDashboard;
using SparkFlow.Server.Application.Farms.Queries.GetFarms;
using SparkFlow.Server.Contracts.Farms.Requests;

namespace SparkFlow.Server.Api.Controllers;

[ApiController]
[Route("api/farms")]
public sealed class FarmsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateFarmRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CreateFarmCommand(
            request.AgentId,
            request.ProfileId,
            request.GameId,
            request.DisplayName,
            request.GoalKind,
            request.TargetCastleLevel,
            request.Priority);

        return (await sender.Send(command, cancellationToken)).ToActionResult(this);
    }

    [HttpGet]
    public async Task<IActionResult> GetFarms(
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        return (await sender.Send(new GetFarmsQuery(), cancellationToken)).ToActionResult(this);
    }

    [HttpGet("{farmId:guid}")]
    public async Task<IActionResult> GetFarm(
        Guid farmId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        return (await sender.Send(new GetFarmDashboardQuery(farmId), cancellationToken)).ToActionResult(this);
    }

    [HttpPut("{farmId:guid}/goal")]
    public async Task<IActionResult> UpdateGoal(
        Guid farmId,
        [FromBody] UpdateFarmGoalRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new UpdateFarmGoalCommand(
            farmId,
            request.GoalKind,
            request.TargetCastleLevel,
            request.Priority);

        return (await sender.Send(command, cancellationToken)).ToActionResult(this);
    }

    [HttpPost("{farmId:guid}/start")]
    public async Task<IActionResult> Start(
        Guid farmId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        return (await sender.Send(new StartFarmCommand(farmId), cancellationToken)).ToActionResult(this);
    }

    [HttpPost("{farmId:guid}/stop")]
    public async Task<IActionResult> Stop(
        Guid farmId,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        return (await sender.Send(new StopFarmCommand(farmId), cancellationToken)).ToActionResult(this);
    }

    [HttpPost("{farmId:guid}/snapshot")]
    public async Task<IActionResult> RecordSnapshot(
        Guid farmId,
        [FromBody] RecordFarmSnapshotRequest request,
        [FromServices] ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new RecordFarmSnapshotCommand(
            farmId,
            request.CastleLevel,
            request.Food,
            request.Wood,
            request.Stone,
            request.Gold,
            request.TroopCount,
            request.ScreenState,
            request.TutorialActive,
            request.RawStateJson);

        return (await sender.Send(command, cancellationToken)).ToActionResult(this);
    }
}
