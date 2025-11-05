using MoneifApi.Domain.Entities;

namespace MoneifApi.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByInviteCodeAsync(string inviteCode);
    Task<User?> GetByReferralCodeAsync(string referralCode);
    Task<User?> GetByIdAsync(string id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<IEnumerable<User>> GetAllAsync();
    Task<bool> DeleteAsync(string id);
}