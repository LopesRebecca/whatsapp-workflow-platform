using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Application;

public interface IMessagePublisher
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : IDomainEvent;
}
