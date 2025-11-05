using Microsoft.EntityFrameworkCore;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;
using MoneifApi.Infrastructure.Data;

namespace MoneifApi.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly ApplicationDbContext _context;

    public TransactionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Transaction>> GetByUserAndPeriodAsync(string userId, int year, int month)
    {
        var startDate = new DateTime(year, month + 1, 1);
        var endDate = startDate.AddMonths(1);

        return await _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.Date >= startDate && 
                       t.Date < endDate)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<(List<Transaction> transactions, int total)> GetByUserAndPeriodPaginatedAsync(string userId, int year, int month, int page, int pageSize)
    {
        var startDate = new DateTime(year, month + 1, 1);
        var endDate = startDate.AddMonths(1);

        var query = _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.Date >= startDate && 
                       t.Date < endDate);

        var total = await query.CountAsync();
        
        var transactions = await query
            .OrderByDescending(t => t.Date)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (transactions, total);
    }

    public async Task<decimal> GetPreviousBalanceAsync(string userId, int year, int month)
    {
        var endDate = new DateTime(year, month + 1, 1);

        var incomeTotal = await _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.Date < endDate && 
                       t.Type == TransactionType.Income)
            .SumAsync(t => t.Amount);

        var expenseTotal = await _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.Date < endDate && 
                       t.Type == TransactionType.Expense)
            .SumAsync(t => t.Amount);

        return incomeTotal - expenseTotal;
    }

    public async Task<Transaction> CreateAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<Transaction?> GetByIdAsync(string id)
    {
        return await _context.Transactions.FindAsync(id);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            transaction.IsDeleted = true;
            transaction.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<Transaction> UpdateAsync(Transaction transaction)
    {
        transaction.UpdatedAt = DateTime.UtcNow;
        _context.Transactions.Update(transaction);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<(List<Transaction> transactions, int total)> GetByUserIdAsync(string userId, int pageNumber, int pageSize)
    {
        var query = _context.Transactions
            .Where(t => t.UserId == userId && !t.IsDeleted);

        var total = await query.CountAsync();
        
        var transactions = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (transactions, total);
    }

    public async Task<List<Transaction>> GetAllByUserIdAsync(string userId)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}