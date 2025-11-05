using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Application.Services;

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _settingsRepository;

    public SettingsService(ISettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<SettingsDto> GetSettingsAsync(string userId)
    {
        var settings = await _settingsRepository.GetByUserIdAsync(userId);
        if (settings == null)
        {
            // Create default settings
            settings = new Settings
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Theme = Theme.Light,
                Language = "pt-BR",
                NotificationsEnabled = true,
                Currency = "BRL",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            settings = await _settingsRepository.CreateAsync(settings);
        }

        return new SettingsDto
        {
            Id = settings.Id,
            Theme = settings.Theme.ToString(),
            Language = settings.Language,
            NotificationsEnabled = settings.NotificationsEnabled,
            Currency = settings.Currency
        };
    }

    public async Task<SettingsDto> UpdateSettingsAsync(string userId, UpdateSettingsDto updateDto)
    {
        var settings = await _settingsRepository.GetByUserIdAsync(userId);
        if (settings == null)
        {
            // Create new settings with provided values
            settings = new Settings
            {
                Id = Guid.NewGuid().ToString(),
                UserId = userId,
                Theme = updateDto.Theme,
                Language = updateDto.Language,
                NotificationsEnabled = updateDto.NotificationsEnabled,
                Currency = updateDto.Currency,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            settings = await _settingsRepository.CreateAsync(settings);
        }
        else
        {
            // Update existing settings
            settings.Theme = updateDto.Theme;
            settings.Language = updateDto.Language;
            settings.NotificationsEnabled = updateDto.NotificationsEnabled;
            settings.Currency = updateDto.Currency;
            settings.UpdatedAt = DateTime.UtcNow;

            settings = await _settingsRepository.UpdateAsync(settings);
        }

        return new SettingsDto
        {
            Id = settings.Id,
            Theme = settings.Theme.ToString(),
            Language = settings.Language,
            NotificationsEnabled = settings.NotificationsEnabled,
            Currency = settings.Currency
        };
    }
}