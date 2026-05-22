namespace WhatsAppWorkflow.Application;

public sealed record AttachmentUploadRequest(string FileName, string ContentType, Stream Content, string TenantScope);
