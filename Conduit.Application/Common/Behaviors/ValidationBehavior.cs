using Conduit.Application.Common.Results;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse> (
    ILogger<ValidationBehavior<TRequest, TResponse>> logger,
    IValidator<TRequest>? validator = null
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (validator is null)
        {
            return await next(cancellationToken);
        }

        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("Validating {RequestName}.", typeof(TRequest).Name);
        }

        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (validationResult.IsValid)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.LogDebug("{RequestName} passed validation.", typeof(TRequest).Name);
            }
            
            return await next(cancellationToken);
        }

        if (logger.IsEnabled(LogLevel.Debug))
        {
            logger.LogDebug("{RequestName} failed validation with {ErrorCount} errors.", typeof(TRequest).Name,
                validationResult.Errors.Count);
        }
        
        var errors = validationResult.Errors
            .ConvertAll(
                error => Error.Validation(
                    code: error.PropertyName,
                    description: error.ErrorMessage
                )
            );
        return (dynamic)errors;
    }
}