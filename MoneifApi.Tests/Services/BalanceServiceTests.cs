using Xunit;
using Moq;
using MoneifApi.Application.Services;
using MoneifApi.Application.Interfaces;
using MoneifApi.Application.DTOs;
using MoneifApi.Domain.Entities;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Tests.Services;

public class BalanceServiceTests
{
    private readonly Mock<ITransactionRepository> _mockTransactionRepository;
    private readonly Mock<ICacheService> _mockCacheService;
    private readonly BalanceService _balanceService;

    public BalanceServiceTests()
    {
        _mockTransactionRepository = new Mock<ITransactionRepository>();
        _mockCacheService = new Mock<ICacheService>();
        _balanceService = new BalanceService(
            _mockTransactionRepository.Object,
            _mockCacheService.Object
        );
    }

    [Fact]
    public async Task GetBalanceAsync_WithCachedData_ReturnsCachedBalance()
    {
        // Arrange
        var userId = "user123";
        var cachedBalance = new BalanceDto
        {
            TotalIncome = 1000.00m,
            TotalExpense = 300.00m,
            CurrentBalance = 700.00m,
            TransactionCount = 5
        };

        _mockCacheService.Setup(x => x.GetAsync<BalanceDto>(It.IsAny<string>()))
            .ReturnsAsync(cachedBalance);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(cachedBalance.TotalIncome, result.TotalIncome);
        Assert.Equal(cachedBalance.TotalExpense, result.TotalExpense);
        Assert.Equal(cachedBalance.CurrentBalance, result.CurrentBalance);
        Assert.Equal(cachedBalance.TransactionCount, result.TransactionCount);
        
        // Verify that repository was not called (cache hit)
        _mockTransactionRepository.Verify(x => x.GetAllByUserIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetBalanceAsync_NoCachedData_CalculatesAndCachesBalance()
    {
        // Arrange
        var userId = "user123";
        var transactions = new List<Transaction>
        {
            new() { Id = "1", UserId = userId, Amount = 500.00m, Type = TransactionType.Income },
            new() { Id = "2", UserId = userId, Amount = 300.00m, Type = TransactionType.Income },
            new() { Id = "3", UserId = userId, Amount = 150.00m, Type = TransactionType.Expense },
            new() { Id = "4", UserId = userId, Amount = 50.00m, Type = TransactionType.Expense }
        };

        _mockCacheService.Setup(x => x.GetAsync<BalanceDto>(It.IsAny<string>()))
            .ReturnsAsync((BalanceDto?)null);
        _mockTransactionRepository.Setup(x => x.GetAllByUserIdAsync(userId))
            .ReturnsAsync(transactions);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(800.00m, result.TotalIncome);  // 500 + 300
        Assert.Equal(200.00m, result.TotalExpense); // 150 + 50
        Assert.Equal(600.00m, result.CurrentBalance); // 800 - 200
        Assert.Equal(4, result.TransactionCount);

        // Verify cache was set
        _mockCacheService.Verify(x => x.SetAsync(It.IsAny<string>(), It.IsAny<BalanceDto>(), It.IsAny<TimeSpan>()), Times.Once);
    }

    [Fact]
    public async Task GetBalanceAsync_NoTransactions_ReturnsZeroBalance()
    {
        // Arrange
        var userId = "user123";
        var transactions = new List<Transaction>();

        _mockCacheService.Setup(x => x.GetAsync<BalanceDto>(It.IsAny<string>()))
            .ReturnsAsync((BalanceDto?)null);
        _mockTransactionRepository.Setup(x => x.GetAllByUserIdAsync(userId))
            .ReturnsAsync(transactions);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(0.00m, result.TotalIncome);
        Assert.Equal(0.00m, result.TotalExpense);
        Assert.Equal(0.00m, result.CurrentBalance);
        Assert.Equal(0, result.TransactionCount);
    }

    [Fact]
    public async Task GetBalanceAsync_OnlyIncomeTransactions_CalculatesCorrectly()
    {
        // Arrange
        var userId = "user123";
        var transactions = new List<Transaction>
        {
            new() { Id = "1", UserId = userId, Amount = 1000.00m, Type = TransactionType.Income },
            new() { Id = "2", UserId = userId, Amount = 500.00m, Type = TransactionType.Income }
        };

        _mockCacheService.Setup(x => x.GetAsync<BalanceDto>(It.IsAny<string>()))
            .ReturnsAsync((BalanceDto?)null);
        _mockTransactionRepository.Setup(x => x.GetAllByUserIdAsync(userId))
            .ReturnsAsync(transactions);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.Equal(1500.00m, result.TotalIncome);
        Assert.Equal(0.00m, result.TotalExpense);
        Assert.Equal(1500.00m, result.CurrentBalance);
        Assert.Equal(2, result.TransactionCount);
    }

    [Fact]
    public async Task GetBalanceAsync_OnlyExpenseTransactions_CalculatesCorrectly()
    {
        // Arrange
        var userId = "user123";
        var transactions = new List<Transaction>
        {
            new() { Id = "1", UserId = userId, Amount = 200.00m, Type = TransactionType.Expense },
            new() { Id = "2", UserId = userId, Amount = 100.00m, Type = TransactionType.Expense }
        };

        _mockCacheService.Setup(x => x.GetAsync<BalanceDto>(It.IsAny<string>()))
            .ReturnsAsync((BalanceDto?)null);
        _mockTransactionRepository.Setup(x => x.GetAllByUserIdAsync(userId))
            .ReturnsAsync(transactions);

        // Act
        var result = await _balanceService.GetBalanceAsync(userId);

        // Assert
        Assert.Equal(0.00m, result.TotalIncome);
        Assert.Equal(300.00m, result.TotalExpense);
        Assert.Equal(-300.00m, result.CurrentBalance); // Negative balance
        Assert.Equal(2, result.TransactionCount);
    }
}