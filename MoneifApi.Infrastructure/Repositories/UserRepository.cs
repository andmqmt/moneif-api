using Microsoft.EntityFrameworkCore;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;
using MoneifApi.Infrastructure.Data;

namespace MoneifApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByInviteCodeAsync(string inviteCode)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.InviteCode.ToUpper() == inviteCode.ToUpper());
    }

    public async Task<User?> GetByReferralCodeAsync(string referralCode)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.MyReferralCode.ToUpper() == referralCode.ToUpper());
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await _context.Users
            .Include(u => u.Settings)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Settings)
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}