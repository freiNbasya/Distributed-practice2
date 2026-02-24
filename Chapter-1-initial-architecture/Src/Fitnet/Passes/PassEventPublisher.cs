namespace EvolutionaryArchitecture.Fitnet.Passes;

using Application;
using Common.Events.EventBus;
using MarkPassAsExpired.Events;
using RegisterPass.Events;

internal sealed class PassEventPublisher(IEventBus eventBus) : IPassEventPublisher
{
    public Task PublishPassRegisteredAsync(Guid passId, CancellationToken cancellationToken = default)
    {
        var evt = PassRegisteredEvent.Create(passId);
        return eventBus.PublishAsync(evt, cancellationToken);
    }

    public Task PublishPassExpiredAsync(Guid passId, Guid customerId, DateTimeOffset occurredAt, CancellationToken cancellationToken = default)
    {
        var evt = PassExpiredEvent.Create(passId, customerId, occurredAt);
        return eventBus.PublishAsync(evt, cancellationToken);
    }
}
