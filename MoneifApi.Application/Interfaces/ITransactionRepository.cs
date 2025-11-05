using MoneifApi.Domain.Entities;

namespace MoneifApi.Application.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetByUserAndPeriodAsync(string userId, int year, int month);
    Task<(List<Transaction> transactions, int total)> GetByUserAndPeriodPaginatedAsync(string userId, int year, int month, int page, int pageSize);
    Task<decimal> GetPreviousBalanceAsync(string userId, int year, int month);
    Task<Transaction> CreateAsync(Transaction transaction);
    Task<Transaction?> GetByIdAsync(string id);
    Task<bool> DeleteAsync(string id);
    Task<Transaction> UpdateAsync(Transaction transaction);
    Task<List<Transaction>> GetAllByUserIdAsync(string userId);
    Task<(List<Transaction> transactions, int total)> GetByUserIdAsync(string userId, int pageNumber, int pageSize);
}