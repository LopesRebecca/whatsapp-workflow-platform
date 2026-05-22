using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class SubmissionField : Entity<Guid>
{
    private SubmissionField()
        : base(Guid.Empty)
    {
    }

    public SubmissionField(Guid id, SubmissionId submissionId, string key, string? value)
        : base(id)
    {
        SubmissionId = submissionId;
        Key = string.IsNullOrWhiteSpace(key) ? throw new ArgumentException("Field key is required.", nameof(key)) : key.Trim();
        Value = value?.Trim();
    }

    public SubmissionId SubmissionId { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string? Value { get; private set; }

    public void UpdateValue(string? value)
    {
        Value = value?.Trim();
    }
}
