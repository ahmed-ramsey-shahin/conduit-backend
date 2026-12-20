using FluentValidation;

namespace Conduit.Application.Features.Users.Commands.CreateUserCommand;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.Username)
            .Matches("^[A-Za-z0-9_]{3,25}$")
            .WithErrorCode("ValidationFailed")
            .WithMessage("Username is invalid");
        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(64)
            .WithErrorCode("ValidationFailed")
            .WithMessage("Password is invalid");
        RuleFor(command => command.Email)
            .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
            .WithErrorCode("ValidationFailed")
            .WithMessage("Email is invalid");
    }
}