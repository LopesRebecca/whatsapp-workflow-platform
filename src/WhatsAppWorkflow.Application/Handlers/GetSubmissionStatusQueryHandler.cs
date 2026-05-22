using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class GetSubmissionStatusQueryHandler(ISubmissionRepository submissionRepository)
    : IRequestHandler<GetSubmissionStatusQuery, GetSubmissionStatusResult>
{
    public async Task<GetSubmissionStatusResult> Handle(GetSubmissionStatusQuery request, CancellationToken cancellationToken)
    {
        var submission = await submissionRepository.GetByIdAsync(new SubmissionId(request.SubmissionId), cancellationToken)
            ?? throw new InvalidOperationException($"Submission {request.SubmissionId} was not found.");

        var fields = submission.Fields.ToDictionary(x => x.Key, x => x.Value);
        return new GetSubmissionStatusResult(submission.Id.Value, submission.Status, fields);
    }
}
