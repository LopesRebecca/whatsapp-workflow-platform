using System.Text.RegularExpressions;

namespace WhatsAppWorkflow.Domain;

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
