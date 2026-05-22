namespace WhatsAppWorkflow.Domain;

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
