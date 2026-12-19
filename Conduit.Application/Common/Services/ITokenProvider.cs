using System.Security.Claims;

namespace Conduit.Application.Common.Services;

public interface ITokenProvider
{
    TokenDto? GenerateAccessToken(Guid userId, string username);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}