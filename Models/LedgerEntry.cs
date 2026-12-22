namespace KoloPayoutService.Models;

public class LedgerEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WalletId { get; set; }
    public Wallet? Wallet { get; set; }
    public Guid? PayoutId { get; set; }
    public LedgerEntryType Type { get; set; }
    public Money Amount { get; set; } = Money.Zero;
    public Money BalanceAfter { get; set; } = Money.Zero;
    public string Reference { get; set; } = string.Empty;
    public Guid? ReversalOfId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
