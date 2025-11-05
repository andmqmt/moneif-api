using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Application.Services;

public class BalanceService : IBalanceService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICacheService _cacheService;

    public BalanceService(ITransactionRepository transactionRepository, ICacheService cacheService)
    {
        _transactionRepository = transactionRepository;
        _cacheService = cacheService;
    }

    public async Task<BalanceDto> GetBalanceAsync(string userId)
    {
        // Check cache first
        var cacheKey = $"balance:{userId}";
        var cachedBalance = await _cacheService.GetAsync<BalanceDto>(cacheKey);
        
        if (cachedBalance != null)
        {
            return cachedBalance;
        }

        // Calculate balance from database
        var transactions = await _transactionRepository.GetAllByUserIdAsync(userId);
        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);
        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var balance = new BalanceDto
        {
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            CurrentBalance = totalIncome - totalExpense,
            TransactionCount = transactions.Count()
        };

        // Cache the result
        await _cacheService.SetAsync(cacheKey, balance, TimeSpan.FromMinutes(15));

        return balance;
    }
}