using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Application;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class MinioAttachmentStorage(ILogger<MinioAttachmentStorage> logger) : IAttachmentStorage
{
    public async Task<StoredAttachment> SaveAsync(AttachmentUploadRequest request, CancellationToken cancellationToken)
    {
        await Task.Yield();
        var storageKey = $"{request.TenantScope}/{Guid.NewGuid():N}/{request.FileName}";
        logger.LogInformation("Attachment persisted with storage key {StorageKey}. Stub MinIO integration active.", storageKey);
        return new StoredAttachment(storageKey, new Uri($"https://minio.local/{storageKey}"));
    }
}
