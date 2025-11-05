using MoneifApi.Application.DTOs;

namespace MoneifApi.Application.Interfaces;

public interface ITransactionService
{
    Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createDto, string userId);
    Task<PaginatedResult<TransactionDto>> GetTransactionsAsync(string userId, int pageNumber, int pageSize);
    Task<TransactionDto?> UpdateTransactionAsync(string transactionId, UpdateTransactionDto updateDto, string userId);
    Task<bool> DeleteTransactionAsync(string transactionId, string userId);
}