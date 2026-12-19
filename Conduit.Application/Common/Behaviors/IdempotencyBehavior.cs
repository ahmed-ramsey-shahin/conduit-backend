using Conduit.Application.Common.Interfaces;
using Conduit.Application.Common.Results;
using Conduit.Application.Common.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Common.Behaviors;

public class IdempotencyBehavior<TRequest, TResponse>(
    ICacheService cacheService,
    ILogger<IdempotencyBehavior<TRequest, TResponse>> logger,
    IUserService userService
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not IIdempotentCommand idempotentCommand)
        {
            return await next(cancellationToken);
        }

        var userId = userService.UserId;

        if (userId is null)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning(
                    "Idempotent command {CommandName} was called without an authenticated user and was rejected.",
                    typeof(TRequest).Name);
            }

            return (dynamic)Error.Unauthorized("Idempotency.Unauthenticated",
                "You must be signed in to use an idempotency key.");
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation(
                "Checking cache for {RequestName} and {IdempotencyKey}.",
                typeof(TRequest).Name,
                idempotentCommand.IdempotencyKey
            );
        }

        var key = $"{userId}:{idempotentCommand.IdempotencyKey}";
        var cacheResult = await cacheService.GetAsync<TResponse>(key, cancellationToken);

        if (cacheResult is not null)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Returned cached idempotent result.");
            }

            return cacheResult;
        }

        var lockKey = $"{key}_lock";
        var lockAcquired =
            await cacheService.TrySetAsync(lockKey, "InProgress", TimeSpan.FromMinutes(2), cancellationToken);

        if (!lockAcquired)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("{IdempotencyKey} is already in progress.", key);
            }

            return (dynamic)Error.Conflict("Idempotency.Conflict", "Request is already in progress.");
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("{IdempotencyKey} was not found in the cache.", key);
        }

        try
        {
            var result = await next(cancellationToken);
            if (result.IsError)
            {
                if (logger.IsEnabled(LogLevel.Warning))
                {
                    logger.LogWarning("An error occurred while executing the command. {@Errors}.", result.Errors);
                }

                return result;
            }

            await cacheService.SetAsync(key, result, TimeSpan.FromMinutes(3),
                cancellationToken);
            return result;
        }
        finally
        {
            await cacheService.RemoveAsync(lockKey, cancellationToken);
        }
    }
}