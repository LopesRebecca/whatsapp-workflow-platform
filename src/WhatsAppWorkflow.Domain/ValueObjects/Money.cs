namespace WhatsAppWorkflow.Domain;

public sealed record Money
{
    public Money(decimal amount, string currency = "BRL")
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Money amount cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }

    public decimal Amount { get; init; }
    public string Currency { get; init; }
}
