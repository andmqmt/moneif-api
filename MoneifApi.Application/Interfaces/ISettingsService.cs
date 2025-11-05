using MoneifApi.Application.DTOs;

namespace MoneifApi.Application.Interfaces;

public interface ISettingsService
{
    Task<SettingsDto> GetSettingsAsync(string userId);
    Task<SettingsDto> UpdateSettingsAsync(string userId, UpdateSettingsDto request);
}