using MoneifApi.Domain.Entities;

namespace MoneifApi.Application.Interfaces;

public interface ISettingsRepository
{
    Task<Settings?> GetByUserIdAsync(string userId);
    Task<Settings> CreateAsync(Settings settings);
    Task<Settings> UpdateAsync(Settings settings);
}