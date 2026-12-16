using System;

namespace KoloPayoutService.Models;

public class Wallet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MerchantId { get; set; }
    public Merchant? Merchant { get; set; }
    public Money Balance { get; set; } = Money.Zero;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
