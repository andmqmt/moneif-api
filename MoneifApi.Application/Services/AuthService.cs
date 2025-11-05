using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;

namespace MoneifApi.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IInviteCodeService _inviteCodeService;

    public AuthService(
        IUserRepository userRepository, 
        IJwtService jwtService,
        IInviteCodeService inviteCodeService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _inviteCodeService = inviteCodeService;
    }

    public async Task<RegisterUserResponse> RegisterUserAsync(RegisterUserRequest request)
    {
        try
        {
            // Validar se o email já existe
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return new RegisterUserResponse(false, Message: "Email já cadastrado");
            }

            // Validar código de convite (se fornecido)
            User? referringUser = null;
            if (!string.IsNullOrEmpty(request.ReferredByCode))
            {
                referringUser = await _userRepository.GetByReferralCodeAsync(request.ReferredByCode);
                if (referringUser == null)
                {
                    return new RegisterUserResponse(false, Message: "Código de indicação inválido");
                }
            }

            // Gerar códigos únicos
            var inviteCode = await _inviteCodeService.GenerateUniqueCodeAsync(request.Name);
            var myReferralCode = await _inviteCodeService.GenerateUniqueCodeAsync(request.Name + "REF");

            // Criar usuário
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone ?? string.Empty,
                InviteCode = inviteCode,
                MyReferralCode = myReferralCode,
                ReferredByCode = request.ReferredByCode,
                IsActive = true
            };

            user = await _userRepository.CreateAsync(user);

            // Gerar tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.InviteCode);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Atualizar refresh token no usuário
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = _jwtService.GetRefreshTokenExpiry();
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            return new RegisterUserResponse(
                true, 
                user.Id, 
                accessToken, 
                refreshToken, 
                myReferralCode, 
                "Usuário registrado com sucesso"
            );
        }
        catch (Exception ex)
        {
            return new RegisterUserResponse(false, Message: $"Erro interno: {ex.Message}");
        }
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            var user = await _userRepository.GetByInviteCodeAsync(request.InviteCode);
            if (user == null)
            {
                return new LoginResponse(false, Message: "Código de convite não encontrado");
            }

            if (!user.IsActive)
            {
                return new LoginResponse(false, Message: "Usuário inativo");
            }

            // Gerar novos tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.InviteCode);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Atualizar dados de login
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = _jwtService.GetRefreshTokenExpiry();
            user.LastLoginAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            var userDto = new UserDto(
                user.Id,
                user.Name,
                user.Email,
                user.Phone,
                user.InviteCode,
                user.MyReferralCode,
                user.ReferredByCode,
                user.IsActive,
                user.LastLoginAt,
                user.CreatedAt
            );

            return new LoginResponse(true, user.Id, accessToken, refreshToken, userDto, "Login realizado com sucesso");
        }
        catch (Exception ex)
        {
            return new LoginResponse(false, Message: $"Erro interno: {ex.Message}");
        }
    }

    public async Task<RefreshTokenResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        try
        {
            // Encontrar usuário pelo refresh token
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u => 
                u.RefreshToken == request.RefreshToken && 
                u.RefreshTokenExpiry > DateTime.UtcNow);

            if (user == null)
            {
                return new RefreshTokenResponse(false, Message: "Refresh token inválido ou expirado");
            }

            // Gerar novos tokens
            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Email, user.InviteCode);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // Atualizar refresh token
            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = _jwtService.GetRefreshTokenExpiry();
            await _userRepository.UpdateAsync(user);

            return new RefreshTokenResponse(true, accessToken, newRefreshToken, "Tokens atualizados com sucesso");
        }
        catch (Exception ex)
        {
            return new RefreshTokenResponse(false, Message: $"Erro interno: {ex.Message}");
        }
    }

    public async Task<ValidateInviteCodeResponse> ValidateInviteCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return new ValidateInviteCodeResponse(false, Message: "Código inválido");
        }

        var user = await _userRepository.GetByInviteCodeAsync(code);
        if (user == null)
        {
            return new ValidateInviteCodeResponse(false, Message: "Código não encontrado");
        }

        if (!user.IsActive)
        {
            return new ValidateInviteCodeResponse(false, Message: "Usuário inativo");
        }

        return new ValidateInviteCodeResponse(true, user.Id, "Código válido");
    }
}