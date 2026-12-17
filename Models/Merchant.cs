namespace KoloPayoutService.Models;

public class Merchant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public MerchantStatus Status { get; set; } = MerchantStatus.Active;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<BankAccount> BankAccounts { get; set; } = new();
    public Wallet? Wallet { get; set; }
}
