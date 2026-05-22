using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public interface ISubmissionRepository
{
    Task AddAsync(Submission submission, CancellationToken cancellationToken);
    Task<Submission?> GetByIdAsync(SubmissionId submissionId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Submission>> ListAsync(TenantId? tenantId, CancellationToken cancellationToken);
    Task AddAttachmentAsync(Attachment attachment, CancellationToken cancellationToken);
    Task<Attachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken);
    Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken);
    Task AddPaymentValidationAsync(PaymentValidation paymentValidation, CancellationToken cancellationToken);
}
