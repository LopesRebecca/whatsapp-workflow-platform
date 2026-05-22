namespace WhatsAppWorkflow.Application;

public interface IAttachmentStorage
{
    Task<StoredAttachment> SaveAsync(AttachmentUploadRequest request, CancellationToken cancellationToken);
}
