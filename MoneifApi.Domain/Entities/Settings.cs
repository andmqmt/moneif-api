using MoneifApi.Domain.Common;
using MoneifApi.Domain.Enums;

namespace MoneifApi.Domain.Entities;

public class Settings : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public decimal ExcellentThreshold { get; set; }
    public decimal GoodThreshold { get; set; }
    public decimal PoorThreshold { get; set; }
    public Theme Theme { get; set; }
    public string Language { get; set; } = "pt-BR";
    public bool NotificationsEnabled { get; set; } = true;
    public string Currency { get; set; } = "BRL";
    
    public User User { get; set; } = null!;
}