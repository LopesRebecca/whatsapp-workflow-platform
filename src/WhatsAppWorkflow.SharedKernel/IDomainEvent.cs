namespace WhatsAppWorkflow.SharedKernel;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
