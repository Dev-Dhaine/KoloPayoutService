using Microsoft.EntityFrameworkCore.Storage.ValueConversion;


namespace KoloPayoutService.Models;
public record Money(long Amount, string Currency)
{
    public Money(long amount) : this(amount, "NGN") { }

    public static Money Zero => new(0, "NGN");

    public Money Plus(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Minus(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("Currency mismatch");
    }
}

public class MoneyConverter : ValueConverter<Money, long>
{
    public MoneyConverter() : base(m => m.Amount, v => new Money(v, "NGN")) { }
}
