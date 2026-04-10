// -----------------------------------------------------------------------------
// File: ValidationBehavior.cs
// Path: ./src/Server/SparkFlow.Server.Application/Common/Behaviors/ValidationBehavior.cs
// Summary:
//   Implements the ValidationBehavior component.
//
// Responsibilities:
//   - Provide the implementation for ValidationBehavior
//   - Keep this file scoped to its assigned code area
//
// Notes:
//   - Uses the standard SparkFlow source header format
// -----------------------------------------------------------------------------
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using SparkFlow.Server.Application.Common.Exceptions;

namespace SparkFlow.Server.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
	private readonly IEnumerable<IValidator<TRequest>> _validators;

	public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
	{
		_validators = validators;
	}

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		if (!_validators.Any())
		{
			return await next();
		}
		ValidationContext<TRequest> context = new ValidationContext<TRequest>(request);
		List<ValidationFailure> failures = (from error in (await Task.WhenAll(_validators.Select((IValidator<TRequest> validator) => validator.ValidateAsync(context, cancellationToken)))).SelectMany((ValidationResult result) => result.Errors)
			where error != null
			select error).ToList();
		if (failures.Count != 0)
		{
			Dictionary<string, string[]> errors = (from error in failures
				group error by error.PropertyName).ToDictionary((IGrouping<string, ValidationFailure> group) => group.Key, (IGrouping<string, ValidationFailure> group) => group.Select((ValidationFailure error) => error.ErrorMessage).Distinct().ToArray());
			throw new RequestValidationException(errors);
		}
		return await next();
	}
}
