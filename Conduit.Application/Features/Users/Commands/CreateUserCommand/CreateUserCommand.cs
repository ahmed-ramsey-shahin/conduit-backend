using Conduit.Application.Common.Interfaces;
using Conduit.Application.Common.Results;
using MediatR;

namespace Conduit.Application.Features.Users.Commands.CreateUserCommand;

public sealed record CreateUserCommand : IRequest<Result<Guid>>, IIdempotentCommand
{
    public string Username { get; init; } = null!;
    public string Password { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string IdempotencyKey { get; init; } = null!;
}