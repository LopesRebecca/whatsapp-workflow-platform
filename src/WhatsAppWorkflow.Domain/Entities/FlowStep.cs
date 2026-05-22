using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class FlowStep : Entity<Guid>
{
    private FlowStep()
        : base(Guid.Empty)
    {
    }

    public FlowStep(Guid id, int order, string key, string prompt, FlowStepType type, bool isRequired)
        : base(id)
    {
        Order = order;
        Key = string.IsNullOrWhiteSpace(key) ? throw new ArgumentException("Step key is required.", nameof(key)) : key.Trim();
        Prompt = string.IsNullOrWhiteSpace(prompt) ? throw new ArgumentException("Step prompt is required.", nameof(prompt)) : prompt.Trim();
        Type = type;
        IsRequired = isRequired;
    }

    public Guid FlowVersionId { get; private set; }
    public int Order { get; private set; }
    public string Key { get; private set; } = string.Empty;
    public string Prompt { get; private set; } = string.Empty;
    public FlowStepType Type { get; private set; }
    public bool IsRequired { get; private set; }
}
