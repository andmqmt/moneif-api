using MoneifApi.Application.DTOs;

namespace MoneifApi.Application.Interfaces;

public interface IAuthService
{
    Task<RegisterUserResponse> RegisterUserAsync(RegisterUserRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task<ValidateInviteCodeResponse> ValidateInviteCodeAsync(string code);
}