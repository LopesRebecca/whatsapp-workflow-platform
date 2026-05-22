using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class UpdateSubmissionFieldCommandHandler(
    ISubmissionRepository submissionRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSubmissionFieldCommand, UpdateSubmissionFieldResult>
{
    public async Task<UpdateSubmissionFieldResult> Handle(UpdateSubmissionFieldCommand request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        submission.SetField(request.Key, request.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateSubmissionFieldResult(request.SubmissionId, request.Key, request.Value);
    }
}
