using Conduit.Application.Common.Repositories;
using Conduit.Application.Common.Results;
using Conduit.Application.Common.Services;
using Conduit.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Conduit.Application.Features.Users.Commands.CreateUserCommand;

public sealed class CreateUserCommandHandler(
    ILogger<CreateUserCommandHandler> logger,
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService
) : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();
        var isEmailUnique = await userRepository.IsEmailUniqueAsync(email, cancellationToken);

        if (!isEmailUnique)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning("Request could not be processed {Email} is not unique.", request.Email);
            }

            return Error.Conflict("User.EmailConflict", "A user with this email already exists.");
        }
        
        var isUsernameUnique = await userRepository.IsUsernameUniqueAsync(username, cancellationToken);

        if (!isUsernameUnique)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.LogWarning("Request could not be processed {Username} is not unique.", request.Username);
            }
            
            return Error.Conflict("User.UsernameConflict", "A user with this username already exists.");
        }

        var userId = Guid.NewGuid();
        var hashedPassword = passwordHashingService.Hash(request.Password);
        var creationResult = UserEntity.Create(userId, request.Username, request.Email, hashedPassword);
        await userRepository.AddAsync(creationResult, cancellationToken);
        return creationResult.Id;
    }
}