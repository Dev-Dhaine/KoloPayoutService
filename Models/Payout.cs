using KoloPayoutService.Exceptions;

namespace KoloPayoutService.Models;

public class Payout
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MerchantId { get; set; }
    public Merchant? Merchant { get; set; }
    public Guid WalletId { get; set; }
    public Guid BankAccountId { get; set; }
    public BankAccount? BankAccount { get; set; }
    public Money Amount { get; set; } = Money.Zero;
    public PayoutStatus Status { get; set; } = PayoutStatus.Pending;
    public bool SentToProvider { get; set; }
    public string? FailureReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public uint RowVersion { get; set; }

    public bool IsFinished => Status is PayoutStatus.Paid or PayoutStatus.Failed;

    private static readonly Dictionary<PayoutStatus, PayoutStatus[]> Allowed = new()
    {
        [PayoutStatus.Pending] = [PayoutStatus.Processing],
        [PayoutStatus.Processing] = [PayoutStatus.Paid, PayoutStatus.Failed],
        [PayoutStatus.Paid] = [],
        [PayoutStatus.Failed] = [],
    };

    public static bool CanTransition(PayoutStatus from, PayoutStatus to) => Allowed[from].Contains(to);

    public void MarkProcessing() => MoveTo(PayoutStatus.Processing);

    public void MarkPaid() => MoveTo(PayoutStatus.Paid);

    public void MarkFailed(string reason)
    {
        MoveTo(PayoutStatus.Failed);
        FailureReason = reason;
    }

    private void MoveTo(PayoutStatus next)
    {
        if (!CanTransition(Status, next))
            throw new ConflictException($"Cannot change payout from {Status} to {next}");
        Status = next;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
