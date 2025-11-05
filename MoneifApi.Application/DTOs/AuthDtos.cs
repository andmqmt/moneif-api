namespace MoneifApi.Application.DTOs;

public record RegisterUserRequest(
    string InviteCode,
    string Name,
    string Email,
    string? Phone = null,
    string? ReferredByCode = null
);

public record RegisterUserResponse(
    bool Success,
    string? UserId = null,
    string? AccessToken = null,
    string? RefreshToken = null,
    string? MyReferralCode = null,
    string? Message = null
);

public record LoginRequest(
    string InviteCode
);

public record LoginResponse(
    bool Success,
    string? UserId = null,
    string? AccessToken = null,
    string? RefreshToken = null,
    UserDto? User = null,
    string? Message = null
);

public record RefreshTokenRequest(
    string RefreshToken
);

public record RefreshTokenResponse(
    bool Success,
    string? AccessToken = null,
    string? RefreshToken = null,
    string? Message = null
);

public record UserDto(
    string Id,
    string Name,
    string Email,
    string? Phone,
    string InviteCode,
    string MyReferralCode,
    string? ReferredByCode,
    bool IsActive,
    DateTime? LastLoginAt,
    DateTime CreatedAt
);