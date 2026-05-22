using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Domain;

public sealed class Payment : AggregateRoot<Guid>
{
    private Payment()
        : base(Guid.Empty)
    {
    }

    public Payment(Guid id, SubmissionId submissionId, Money amount, PaymentStatus status, PixTransactionId? pixTransactionId)
        : base(id)
    {
        SubmissionId = submissionId;
        Amount = amount;
        Status = status;
        PixTransactionId = pixTransactionId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public SubmissionId SubmissionId { get; private set; }
    public Money Amount { get; private set; } = new(0m);
    public PaymentStatus Status { get; private set; }
    public PixTransactionId? PixTransactionId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
