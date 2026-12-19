using Conduit.Application.Common.Results;
using Conduit.Application.Common.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger,
    IUserService userService
) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var userId = userService.UserId;

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Request: {Name} {UserId} {@Request}", requestName, userId, request);
        }
        
        return await next(cancellationToken);
    }
}