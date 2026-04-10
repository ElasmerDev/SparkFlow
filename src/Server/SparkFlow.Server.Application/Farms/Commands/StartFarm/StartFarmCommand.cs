// -----------------------------------------------------------------------------
// File: StartFarmCommand.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StartFarm/StartFarmCommand.cs
// Summary:
//   Command for moving a farm into the running state.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Commands.StartFarm;

public sealed class StartFarmCommand : IRequest<ServiceResult<FarmSummaryDto>>
{
    public StartFarmCommand(Guid farmId)
    {
        FarmId = farmId;
    }

    public Guid FarmId { get; }
}
