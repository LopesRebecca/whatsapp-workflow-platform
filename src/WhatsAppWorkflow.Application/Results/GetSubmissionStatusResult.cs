using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

public sealed record GetSubmissionStatusResult(Guid SubmissionId, SubmissionStatus Status, IReadOnlyDictionary<string, string?> Fields);
