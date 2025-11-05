using System.Security.Claims;

namespace MoneifApi.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(string userId, string email, string inviteCode);
    string GenerateRefreshToken();
    DateTime GetRefreshTokenExpiry();
    ClaimsPrincipal? GetPrincipalFromToken(string token);
    string? GetUserIdFromToken(string token);
}