using MoneifApi.Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace MoneifApi.Application.Services;

public class InviteCodeService : IInviteCodeService
{
    private readonly IUserRepository _userRepository;

    public InviteCodeService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<string> GenerateUniqueCodeAsync(string? baseText = null)
    {
        string code;
        bool isUnique;
        int attempts = 0;
        const int maxAttempts = 10;

        do
        {
            code = GenerateCode(baseText);
            isUnique = await IsCodeUniqueAsync(code);
            attempts++;
        } 
        while (!isUnique && attempts < maxAttempts);

        if (!isUnique)
        {
            // Fallback: use timestamp + random
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var random = Random.Shared.Next(1000, 9999);
            code = $"MN{timestamp}{random}";
        }

        return code;
    }

    public async Task<bool> IsCodeUniqueAsync(string code)
    {
        var existingUser = await _userRepository.GetByInviteCodeAsync(code);
        var existingReferral = await _userRepository.GetByReferralCodeAsync(code);
        
        return existingUser == null && existingReferral == null;
    }

    private static string GenerateCode(string? baseText = null)
    {
        if (!string.IsNullOrEmpty(baseText))
        {
            // Gera código baseado no texto fornecido
            return GenerateFromText(baseText);
        }

        // Gera código aleatório
        return GenerateRandomCode();
    }

    private static string GenerateFromText(string text)
    {
        // Remove espaços e caracteres especiais
        var clean = new string(text.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
        
        if (clean.Length >= 4)
        {
            // Usa as primeiras letras + números aleatórios
            var prefix = clean[..Math.Min(4, clean.Length)];
            var suffix = Random.Shared.Next(100, 999);
            return $"{prefix}{suffix}";
        }

        // Fallback para código aleatório se o texto for muito pequeno
        return GenerateRandomCode();
    }

    private static string GenerateRandomCode()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new char[8];
        
        for (int i = 0; i < random.Length; i++)
        {
            random[i] = chars[Random.Shared.Next(chars.Length)];
        }
        
        return new string(random);
    }
}