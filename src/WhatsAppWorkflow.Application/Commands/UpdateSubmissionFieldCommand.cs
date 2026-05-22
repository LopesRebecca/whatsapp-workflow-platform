using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record UpdateSubmissionFieldCommand(Guid SubmissionId, string Key, string Value) : IRequest<UpdateSubmissionFieldResult>;
