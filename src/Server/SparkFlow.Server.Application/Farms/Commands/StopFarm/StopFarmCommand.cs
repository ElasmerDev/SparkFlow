// -----------------------------------------------------------------------------
// File: StopFarmCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StopFarm/StopFarmCommand.cs
// Summary:
//   Command for moving a farm into the stopped state.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.StopFarm;

public sealed class StopFarmCommand : IRequest<ServiceResult<FarmSummaryDto>>
{
    public StopFarmCommand(Guid farmId)
    {
        FarmId = farmId;
    }

    public Guid FarmId { get; }
}
