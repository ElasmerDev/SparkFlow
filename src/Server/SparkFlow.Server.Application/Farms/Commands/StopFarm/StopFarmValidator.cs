// -----------------------------------------------------------------------------
// File: StopFarmValidator.cs
// Path: ./src/Server/SparkFlow.Server.Application/Farms/Commands/StopFarm/StopFarmValidator.cs
// Summary:
//   Validates stop-farm requests.
// -----------------------------------------------------------------------------
using FluentValidation;

namespace SparkFlow.Server.Application.Farms.Commands.StopFarm;

public sealed class StopFarmValidator : AbstractValidator<StopFarmCommand>
{
    public StopFarmValidator()
    {
        RuleFor(x => x.FarmId)
            .NotEmpty()
            .WithMessage("FarmId is required.");
    }
}
