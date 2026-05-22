using Microsoft.EntityFrameworkCore;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class SubmissionRepository(WorkflowDbContext dbContext) : ISubmissionRepository
{
    public Task AddAsync(Submission submission, CancellationToken cancellationToken)
        => dbContext.Submissions.AddAsync(submission, cancellationToken).AsTask();

    public Task<Submission?> GetByIdAsync(SubmissionId submissionId, CancellationToken cancellationToken)
        => dbContext.Submissions
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);

    public async Task<IReadOnlyCollection<Submission>> ListAsync(TenantId? tenantId, CancellationToken cancellationToken)
    {
        var query = dbContext.Submissions.Include(x => x.Fields).AsQueryable();
        if (tenantId.HasValue)
        {
            query = query.Where(x => x.TenantId == tenantId.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task AddAttachmentAsync(Attachment attachment, CancellationToken cancellationToken)
        => dbContext.Attachments.AddAsync(attachment, cancellationToken).AsTask();

    public Task<Attachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken)
        => dbContext.Attachments.FirstOrDefaultAsync(x => x.Id == attachmentId, cancellationToken);

    public Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken)
        => dbContext.Payments.AddAsync(payment, cancellationToken).AsTask();

    public Task AddPaymentValidationAsync(PaymentValidation paymentValidation, CancellationToken cancellationToken)
        => dbContext.PaymentValidations.AddAsync(paymentValidation, cancellationToken).AsTask();
}
