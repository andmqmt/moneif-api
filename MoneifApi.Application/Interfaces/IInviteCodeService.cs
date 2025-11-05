namespace MoneifApi.Application.Interfaces;

public interface IInviteCodeService
{
    Task<string> GenerateUniqueCodeAsync(string? baseText = null);
    Task<bool> IsCodeUniqueAsync(string code);
}