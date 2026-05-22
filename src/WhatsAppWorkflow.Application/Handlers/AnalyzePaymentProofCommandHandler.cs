using MediatR;
using WhatsAppWorkflow.Domain;

namespace WhatsAppWorkflow.Application;

internal sealed class AnalyzePaymentProofCommandHandler(
    ISubmissionRepository submissionRepository,
    IPaymentProofAnalyzer paymentProofAnalyzer,
    IPixValidationService pixValidationService,
    IMessagePublisher messagePublisher,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AnalyzePaymentProofCommand, AnalyzePaymentProofResult>
{
    public async Task<AnalyzePaymentProofResult> Handle(AnalyzePaymentProofCommand request, CancellationToken cancellationToken)
    {
        var attachment = await submissionRepository.GetAttachmentByIdAsync(request.AttachmentId, cancellationToken)
            ?? throw new InvalidOperationException($"Attachment {request.AttachmentId} was not found.");

        var analysis = await paymentProofAnalyzer.AnalyzeAsync(attachment, cancellationToken);
        var pixValidation = await pixValidationService.ValidateAsync(analysis, cancellationToken);

        var payment = new Payment(
            Guid.NewGuid(),
            attachment.SubmissionId,
            new Money(analysis.Amount ?? 0m, analysis.Currency),
            pixValidation.IsValid ? PaymentStatus.Approved : PaymentStatus.UnderReview,
            string.IsNullOrWhiteSpace(analysis.PixTransactionId) ? null : new PixTransactionId(analysis.PixTransactionId));

        var validationStatus = pixValidation.IsValid ? PaymentValidationStatus.Valid : PaymentValidationStatus.ManualReview;
        var paymentValidation = new PaymentValidation(Guid.NewGuid(), payment.Id, validationStatus, pixValidation.Reason);

        await submissionRepository.AddPaymentAsync(payment, cancellationToken);
        await submissionRepository.AddPaymentValidationAsync(paymentValidation, cancellationToken);

        foreach (var domainEvent in paymentValidation.DomainEvents)
        {
            await messagePublisher.PublishAsync(domainEvent, cancellationToken);
        }

        paymentValidation.ClearDomainEvents();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AnalyzePaymentProofResult(attachment.Id, validationStatus, analysis.Amount, analysis.PixTransactionId, pixValidation.Reason);
    }
}
