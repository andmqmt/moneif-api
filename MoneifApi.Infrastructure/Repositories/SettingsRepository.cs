using Microsoft.EntityFrameworkCore;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;
using MoneifApi.Infrastructure.Data;

namespace MoneifApi.Infrastructure.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly ApplicationDbContext _context;

    public SettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Settings?> GetByUserIdAsync(string userId)
    {
        return await _context.Settings
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task<Settings> CreateAsync(Settings settings)
    {
        settings.CreatedAt = DateTime.UtcNow;
        settings.UpdatedAt = DateTime.UtcNow;
        
        _context.Settings.Add(settings);
        await _context.SaveChangesAsync();
        
        return settings;
    }

    public async Task<Settings> UpdateAsync(Settings settings)
    {
        settings.UpdatedAt = DateTime.UtcNow;
        
        _context.Settings.Update(settings);
        await _context.SaveChangesAsync();
        
        return settings;
    }
}