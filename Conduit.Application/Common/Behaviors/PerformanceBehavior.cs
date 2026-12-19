using System.Diagnostics;
using Conduit.Application.Common.Results;
using Conduit.Application.Common.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Common.Behaviors;

public class PerformanceBehavior<TRequest, TResponse>(
    ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
    IUserService userService
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var timer = Stopwatch.StartNew();
        timer.Start();
        var response = await next(cancellationToken);
        timer.Stop();
        var elapsedMilliseconds = timer.ElapsedMilliseconds;

        if (elapsedMilliseconds > 500)
        {
            var requestName = typeof(TRequest).Name;
            var userId = userService.UserId;

            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning("Long event request: {Name} ({ElapsedMilliseconds} milliseconds) {UserId} {@Request}.",
                    requestName, elapsedMilliseconds, userId, request);
            }
        }

        return response;
    }
}