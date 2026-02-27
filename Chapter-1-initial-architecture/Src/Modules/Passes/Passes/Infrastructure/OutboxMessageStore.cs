namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Application;

internal sealed class OutboxMessageStore(PassesPersistence context, TimeProvider timeProvider) : IOutboxMessageStore
{
    public Task<Guid> AddAsync(string type, Guid correlationId, string payload, CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid();
        var message = new OutboxMessage
        {
            Id = id,
            Type = type,
            CorrelationId = correlationId,
            Payload = payload,
            CreatedAt = timeProvider.GetUtcNow()
        };
        context.OutboxMessages.Add(message);
        return Task.FromResult(id);
    }
}
