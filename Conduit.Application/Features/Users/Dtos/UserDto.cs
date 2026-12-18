namespace Conduit.Application.Features.Users.Dtos;

public sealed record UserDto
{
    public string Email { get; init; } = null!;
    public string Token { get; init; } = null!;
    public string Username { get; init; } = null!;
    public string? Bio { get; init; }
    public string? Image { get; init; }
}