namespace Conduit.Application.Common.Services;

public sealed record TokenDto
{
    public required string AccessToken { get; init; } = null!;
    public string? RefreshToken { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}