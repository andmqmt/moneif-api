namespace MoneifApi.Application.DTOs;

public record ValidateInviteCodeRequest(string Code);

public record ValidateInviteCodeResponse(bool Valid, string? UserId = null, string? Message = null);

public record CreateTransactionRequest(
    string Description,
    decimal Amount,
    string Type,
    DateTime Date,
    string? Category = null
);

public record TransactionResponse(
    string Id,
    string Description,
    decimal Amount,
    string Type,
    DateTime Date,
    string? Category,
    DateTime CreatedAt
);

public record TransactionListResponse(
    List<TransactionResponse> Transactions,
    int Total,
    int Page,
    int PageSize,
    int TotalPages
);

public record MonthlyBalanceResponse(
    decimal PreviousBalance,
    CurrentMonthData CurrentMonth
);

public record CurrentMonthData(
    int Year,
    int Month,
    List<TransactionResponse> Transactions
);

public record SettingsResponse(
    decimal ExcellentThreshold,
    decimal GoodThreshold,
    decimal PoorThreshold,
    string Theme,
    DateTime? UpdatedAt = null
);

public record UpdateSettingsRequest(
    decimal ExcellentThreshold,
    decimal GoodThreshold,
    decimal PoorThreshold,
    string Theme
);

public class BalanceDto
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal CurrentBalance { get; set; }
    public int TransactionCount { get; set; }
}

public class CreateTransactionDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public MoneifApi.Domain.Enums.TransactionType Type { get; set; }
    public DateTime Date { get; set; }
    public string? Category { get; set; }
}

public class UpdateTransactionDto
{
    public string? Description { get; set; }
    public decimal? Amount { get; set; }
    public string? Category { get; set; }
}

public class TransactionDto
{
    public string Id { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Category { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateSettingsDto
{
    public MoneifApi.Domain.Enums.Theme Theme { get; set; }
    public string Language { get; set; } = string.Empty;
    public bool NotificationsEnabled { get; set; }
    public string Currency { get; set; } = string.Empty;
}

public class SettingsDto
{
    public string Id { get; set; } = string.Empty;
    public string Theme { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public bool NotificationsEnabled { get; set; }
    public string Currency { get; set; } = string.Empty;
}

public class PaginatedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}