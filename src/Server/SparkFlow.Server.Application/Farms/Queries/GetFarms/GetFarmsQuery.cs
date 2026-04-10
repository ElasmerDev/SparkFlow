// -----------------------------------------------------------------------------
// File: GetFarmsQuery.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Queries/GetFarms/GetFarmsQuery.cs
// Summary:
//   Query for listing farms with their latest goal and snapshot state.
// -----------------------------------------------------------------------------
using MediatR;
using SparkFlow.Server.Contracts.Farms.Responses;
using SparkFlow.Shared.Core.Results;

namespace SparkFlow.Server.Application.Farms.Queries.GetFarms;

public sealed class GetFarmsQuery : IRequest<ServiceResult<List<FarmSummaryDto>>>
{
}
