using Conduit.Application.Common.Interfaces;
using Conduit.Application.Common.Services;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Common.Behaviors;

public class CachingBehavior<TRequest, TResponse, TResult>(
    ICacheService cacheService,
    ILogger<CachingBehavior<TRequest, TResponse, TResult>> logger
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult<TResult>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICachedQuery cachedQuery)
        {
            return await next(cancellationToken);
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Checking cache for {RequestName} and {CacheKey}.", typeof(TRequest).Name, cachedQuery.CacheKey);
        }

        var cacheResult = await cacheService.GetAsync<TResult>(cachedQuery.CacheKey, cancellationToken);

        if (cacheResult is not null)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("{CacheKey} was found in the cache.", cachedQuery.CacheKey);
            }

            return (dynamic) Result.Ok(cacheResult);
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("{CacheKey} was not found in cache.", cachedQuery.CacheKey);
        }

        var result = await next(cancellationToken);

        if (result.IsFailed)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning(
                    "An error happened during execution of the command {CommandName}. {@Errors}.",
                    typeof(TRequest).Name,
                    result.Errors
                );
            }

            return result;
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Storing {CacheKey} to cache.", cachedQuery.CacheKey);
        }

        await cacheService.SetAsync(cachedQuery.CacheKey, result.Value, cachedQuery.Expiration, cancellationToken);
        return result;
    }
}