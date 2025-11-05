using MoneifApi.Domain.Common;

namespace MoneifApi.Domain.Entities;

public class User : BaseEntity
{
    public string InviteCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
    
    // Código único que este usuário pode usar para convidar outros
    public string MyReferralCode { get; set; } = string.Empty;
    
    // Código de quem convidou este usuário (opcional)
    public string? ReferredByCode { get; set; }
    
    public ICollection<Transaction> Transactions { get; set; } = [];
    public Settings? Settings { get; set; }
}