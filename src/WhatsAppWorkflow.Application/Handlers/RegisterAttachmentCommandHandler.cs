using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class RegisterAttachmentCommandHandler(
    ISubmissionRepository submissionRepository,
    IAttachmentStorage attachmentStorage,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterAttachmentCommand, RegisterAttachmentResult>
{
    public async Task<RegisterAttachmentResult> Handle(RegisterAttachmentCommand request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        await using var contentStream = new MemoryStream(request.Content, writable: false);
        var storedAttachment = await attachmentStorage.SaveAsync(
            new AttachmentUploadRequest(request.FileName, request.ContentType, contentStream, submission.TenantId.Value.ToString()),
            cancellationToken);

        var attachment = new Attachment(Guid.NewGuid(), submission.Id, request.AttachmentType, request.FileName, request.ContentType, storedAttachment.StorageKey);
        await submissionRepository.AddAttachmentAsync(attachment, cancellationToken);

        foreach (var domainEvent in attachment.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        attachment.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new RegisterAttachmentResult(attachment.Id, attachment.StorageKey);
    }
}
