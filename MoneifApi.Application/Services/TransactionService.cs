using MoneifApi.Application.DTOs;
using MoneifApi.Application.Interfaces;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICacheService _cacheService;
    private readonly IRabbitMQService _rabbitMQService;

    public TransactionService(ITransactionRepository transactionRepository, ICacheService cacheService, IRabbitMQService rabbitMQService)
    {
        _transactionRepository = transactionRepository;
        _cacheService = cacheService;
        _rabbitMQService = rabbitMQService;
    }

    public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createDto, string userId)
    {
        var transaction = new Transaction
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            Description = createDto.Description,
            Amount = createDto.Amount,
            Type = createDto.Type,
            Date = createDto.Date,
            Category = createDto.Category,
            CreatedAt = DateTime.UtcNow
        };

        var createdTransaction = await _transactionRepository.CreateAsync(transaction);

        // Invalidate cache
        await InvalidateBalanceCache(userId);

        // Send notification
        await _rabbitMQService.PublishTransactionNotificationAsync(userId, $"Nova transação: {createDto.Description}");

        return MapToDto(createdTransaction);
    }

    public async Task<PaginatedResult<TransactionDto>> GetTransactionsAsync(string userId, int pageNumber, int pageSize)
    {
        var (transactions, total) = await _transactionRepository.GetByUserIdAsync(userId, pageNumber, pageSize);
        var totalPages = (int)Math.Ceiling((double)total / pageSize);

        return new PaginatedResult<TransactionDto>
        {
            Items = transactions.Select(MapToDto),
            TotalCount = total,
            CurrentPage = pageNumber,
            PageSize = pageSize,
            TotalPages = totalPages
        };
    }

    public async Task<TransactionDto?> UpdateTransactionAsync(string transactionId, UpdateTransactionDto updateDto, string userId)
    {
        var existingTransaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (existingTransaction == null || existingTransaction.UserId != userId)
        {
            return null;
        }

        if (updateDto.Amount.HasValue)
            existingTransaction.Amount = updateDto.Amount.Value;
        
        if (!string.IsNullOrEmpty(updateDto.Description))
            existingTransaction.Description = updateDto.Description;
        
        if (!string.IsNullOrEmpty(updateDto.Category))
            existingTransaction.Category = updateDto.Category;

        var updatedTransaction = await _transactionRepository.UpdateAsync(existingTransaction);

        // Invalidate cache
        await InvalidateBalanceCache(userId);

        return MapToDto(updatedTransaction);
    }

    public async Task<bool> DeleteTransactionAsync(string transactionId, string userId)
    {
        var existingTransaction = await _transactionRepository.GetByIdAsync(transactionId);
        if (existingTransaction == null || existingTransaction.UserId != userId)
        {
            return false;
        }

        var result = await _transactionRepository.DeleteAsync(transactionId);

        if (result)
        {
            // Invalidate cache
            await InvalidateBalanceCache(userId);
        }

        return result;
    }

    private async Task InvalidateBalanceCache(string userId)
    {
        var cacheKey = $"balance:{userId}";
        await _cacheService.RemoveAsync(cacheKey);
    }

    private static TransactionDto MapToDto(Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            Description = transaction.Description,
            Amount = transaction.Amount,
            Type = transaction.Type.ToString(),
            Date = transaction.Date,
            Category = transaction.Category,
            CreatedAt = transaction.CreatedAt
        };
    }
}