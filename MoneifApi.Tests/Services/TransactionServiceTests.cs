using Xunit;
using Moq;
using MoneifApi.Application.Services;
using MoneifApi.Application.Interfaces;
using MoneifApi.Application.DTOs;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Tests.Services;

public class TransactionServiceTests
{
    private readonly Mock<ITransactionRepository> _mockTransactionRepository;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly Mock<IRabbitMQService> _mockRabbitMQService;
    private readonly TransactionService _transactionService;

    public TransactionServiceTests()
    {
        _mockTransactionRepository = new Mock<ITransactionRepository>();
        _mockCacheService = new Mock<ICacheService>();
        _mockRabbitMQService = new Mock<IRabbitMQService>();
        _transactionService = new TransactionService(
            _mockTransactionRepository.Object,
            _mockCacheService.Object,
            _mockRabbitMQService.Object
        );
    }

    [Fact]
    public async Task CreateTransactionAsync_ValidTransaction_ReturnsSuccess()
    {
        // Arrange
        var createDto = new CreateTransactionDto
        {
            Type = TransactionType.Income,
            Amount = 100.50m,
            Description = "Test transaction",
            Category = "Salary"
        };
        var userId = "user123";
        var createdTransaction = new Transaction
        {
            Id = "trans123",
            UserId = userId,
            Type = createDto.Type,
            Amount = createDto.Amount,
            Description = createDto.Description,
            Category = createDto.Category,
            CreatedAt = DateTime.UtcNow
        };

        _mockTransactionRepository.Setup(x => x.CreateAsync(It.IsAny<Transaction>()))
            .ReturnsAsync(createdTransaction);

        // Act
        var result = await _transactionService.CreateTransactionAsync(createDto, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(createdTransaction.Id, result.Id);
        Assert.Equal(createdTransaction.Amount, result.Amount);
        Assert.Equal(createdTransaction.Type.ToString(), result.Type);
        _mockCacheService.Verify(x => x.RemoveAsync(It.IsAny<string>()), Times.AtLeastOnce);
        _mockRabbitMQService.Verify(x => x.PublishTransactionNotificationAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task GetTransactionsAsync_ValidRequest_ReturnsPaginatedResult()
    {
        // Arrange
        var userId = "user123";
        var pageNumber = 1;
        var pageSize = 10;
        var transactions = new List<Transaction>
        {
            new() { Id = "1", UserId = userId, Amount = 100, Type = TransactionType.Income, Description = "Test 1", CreatedAt = DateTime.UtcNow },
            new() { Id = "2", UserId = userId, Amount = 50, Type = TransactionType.Expense, Description = "Test 2", CreatedAt = DateTime.UtcNow }
        };

        _mockTransactionRepository.Setup(x => x.GetByUserIdAsync(userId, pageNumber, pageSize))
            .ReturnsAsync((transactions, 2));

        // Act
        var result = await _transactionService.GetTransactionsAsync(userId, pageNumber, pageSize);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Items.Count());
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.CurrentPage);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(1, result.TotalPages);
    }

    [Fact]
    public async Task UpdateTransactionAsync_ValidTransaction_ReturnsSuccess()
    {
        // Arrange
        var transactionId = "trans123";
        var userId = "user123";
        var updateDto = new UpdateTransactionDto
        {
            Amount = 200.00m,
            Description = "Updated transaction",
            Category = "Updated Category"
        };

        var existingTransaction = new Transaction
        {
            Id = transactionId,
            UserId = userId,
            Amount = 100.00m,
            Description = "Original transaction",
            Category = "Original Category",
            Type = TransactionType.Income,
            CreatedAt = DateTime.UtcNow
        };

        _mockTransactionRepository.Setup(x => x.GetByIdAsync(transactionId))
            .ReturnsAsync(existingTransaction);
        _mockTransactionRepository.Setup(x => x.UpdateAsync(It.IsAny<Transaction>()))
            .ReturnsAsync(existingTransaction);

        // Act
        var result = await _transactionService.UpdateTransactionAsync(transactionId, updateDto, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(updateDto.Amount, result.Amount);
        Assert.Equal(updateDto.Description, result.Description);
        _mockCacheService.Verify(x => x.RemoveAsync(It.IsAny<string>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task UpdateTransactionAsync_TransactionNotFound_ReturnsNull()
    {
        // Arrange
        var transactionId = "nonexistent";
        var userId = "user123";
        var updateDto = new UpdateTransactionDto { Amount = 200.00m };

        _mockTransactionRepository.Setup(x => x.GetByIdAsync(transactionId))
            .ReturnsAsync((Transaction?)null);

        // Act
        var result = await _transactionService.UpdateTransactionAsync(transactionId, updateDto, userId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteTransactionAsync_ValidTransaction_ReturnsTrue()
    {
        // Arrange
        var transactionId = "trans123";
        var userId = "user123";
        var existingTransaction = new Transaction
        {
            Id = transactionId,
            UserId = userId,
            Amount = 100.00m,
            Type = TransactionType.Expense,
            CreatedAt = DateTime.UtcNow
        };

        _mockTransactionRepository.Setup(x => x.GetByIdAsync(transactionId))
            .ReturnsAsync(existingTransaction);
        _mockTransactionRepository.Setup(x => x.DeleteAsync(transactionId))
            .ReturnsAsync(true);

        // Act
        var result = await _transactionService.DeleteTransactionAsync(transactionId, userId);

        // Assert
        Assert.True(result);
        _mockCacheService.Verify(x => x.RemoveAsync(It.IsAny<string>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task DeleteTransactionAsync_TransactionNotFound_ReturnsFalse()
    {
        // Arrange
        var transactionId = "nonexistent";
        var userId = "user123";

        _mockTransactionRepository.Setup(x => x.GetByIdAsync(transactionId))
            .ReturnsAsync((Transaction?)null);

        // Act
        var result = await _transactionService.DeleteTransactionAsync(transactionId, userId);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteTransactionAsync_UnauthorizedUser_ReturnsFalse()
    {
        // Arrange
        var transactionId = "trans123";
        var userId = "user123";
        var otherUserId = "other456";
        var existingTransaction = new Transaction
        {
            Id = transactionId,
            UserId = otherUserId,
            Amount = 100.00m,
            Type = TransactionType.Expense,
            CreatedAt = DateTime.UtcNow
        };

        _mockTransactionRepository.Setup(x => x.GetByIdAsync(transactionId))
            .ReturnsAsync(existingTransaction);

        // Act
        var result = await _transactionService.DeleteTransactionAsync(transactionId, userId);

        // Assert
        Assert.False(result);
    }
}