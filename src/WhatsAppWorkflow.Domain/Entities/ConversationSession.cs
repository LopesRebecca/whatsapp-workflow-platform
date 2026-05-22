using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class ConversationSession : AggregateRoot<Guid>
{
    private ConversationSession()
        : base(Guid.Empty)
    {
    }

    public ConversationSession(Guid id, TenantId tenantId, PhoneNumber phoneNumber)
        : base(id)
    {
        TenantId = tenantId;
        PhoneNumber = phoneNumber;
        Status = ConversationStatus.Active;
        StartedAt = DateTimeOffset.UtcNow;
        UpdatedAt = StartedAt;
    }

    public TenantId TenantId { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; } = new("5511000000000");
    public ConversationStatus Status { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void MarkWaitingForHuman()
    {
        Status = ConversationStatus.WaitingForHuman;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
