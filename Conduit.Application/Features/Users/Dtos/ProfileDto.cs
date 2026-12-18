namespace Conduit.Application.Features.Users.Dtos;

public sealed record ProfileDto
{
    public string Username { get; init; } = null!;
    public string? Bio { get; init; }
    public string? Image { get; init; }
    public bool Following { get; init; }
}