using System.Text.RegularExpressions;

namespace WhatsAppWorkflow.Domain;

public readonly record struct TenantId(Guid Value)
{
    public static TenantId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}

public readonly record struct FlowId(Guid Value)
{
    public static FlowId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}

public readonly record struct SubmissionId(Guid Value)
{
    public static SubmissionId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}

public sealed record PhoneNumber
{
    public PhoneNumber(string value)
    {
        var normalized = Regex.Replace(value ?? string.Empty, "[^0-9]", string.Empty);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new ArgumentException("Phone number cannot be empty.", nameof(value));
        }

        Value = normalized;
    }

    public string Value { get; init; }

    public override string ToString() => Value;
}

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

public sealed record PixTransactionId
{
    public PixTransactionId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Pix transaction identifier is required.", nameof(value));
        }

        Value = value.Trim();
    }

    public string Value { get; init; }

    public override string ToString() => Value;
}
