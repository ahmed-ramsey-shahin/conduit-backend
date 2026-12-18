using MediatR;

namespace Conduit.Application.Common.Interfaces;

public interface ICachedQuery
{
    string CacheKey { get; }
    TimeSpan Expiration { get; }
}

public interface ICachedQuery<out TResponse> : IRequest<TResponse>, ICachedQuery;