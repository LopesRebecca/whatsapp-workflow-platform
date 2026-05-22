using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class PaymentValidation : AggregateRoot<Guid>
{
    private PaymentValidation()
        : base(Guid.Empty)
    {
    }

    public PaymentValidation(Guid id, Guid paymentId, PaymentValidationStatus status, string? reason)
        : base(id)
    {
        PaymentId = paymentId;
        Status = status;
        Reason = reason;
        ValidatedAt = DateTimeOffset.UtcNow;

        Raise(new PaymentValidationCompletedEvent(id, paymentId, status, ValidatedAt));
    }

    public Guid PaymentId { get; private set; }
    public PaymentValidationStatus Status { get; private set; }
    public string? Reason { get; private set; }
    public DateTimeOffset ValidatedAt { get; private set; }
}
