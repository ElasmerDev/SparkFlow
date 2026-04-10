// -----------------------------------------------------------------------------
// File: GetFarmDashboardValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Queries/GetFarmDashboard/GetFarmDashboardValidator.cs
// Summary:
//   Validates requests for a single farm dashboard.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Queries.GetFarmDashboard;

public sealed class GetFarmDashboardValidator : AbstractValidator<GetFarmDashboardQuery>
{
    public GetFarmDashboardValidator()
    {
        RuleFor(x => x.FarmId)
            .NotEmpty()
            .WithMessage("FarmId is required.");
    }
}
