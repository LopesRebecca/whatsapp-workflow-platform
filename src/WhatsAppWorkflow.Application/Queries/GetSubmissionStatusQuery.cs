using MediatR;

namespace WhatsAppWorkflow.Application;

public sealed record GetSubmissionStatusQuery(Guid SubmissionId) : IRequest<GetSubmissionStatusResult>;
