using Microsoft.Extensions.Logging;
using WhatsAppWorkflow.Application;
using WhatsAppWorkflow.SharedKernel;

namespace WhatsAppWorkflow.Infrastructure;

internal sealed class RabbitMqMessagePublisher(ILogger<RabbitMqMessagePublisher> logger) : IMessagePublisher
{
    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
        where TEvent : IDomainEvent
    {
        logger.LogInformation("Publishing event {EventType} at {OccurredAt}. Stub RabbitMQ publisher active.", typeof(TEvent).Name, @event.OccurredAt);
        return Task.CompletedTask;
    }
}
