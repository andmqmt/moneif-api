using MoneifApi.Domain.Common;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Domain.Entities;

public class Transaction : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public DateTime Date { get; set; }
    public string? Category { get; set; }
    public bool IsDeleted { get; set; } = false;
    
    public User User { get; set; } = null!;
}