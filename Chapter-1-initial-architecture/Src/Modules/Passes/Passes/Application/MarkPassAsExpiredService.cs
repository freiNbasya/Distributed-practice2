namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

using System.Text.Json;

public sealed class MarkPassAsExpiredService(
    IPassRepository repository,
    IOutboxMessageStore outboxStore,
    IOutboxMessageReader outboxReader,
    ISagaStateStore sagaStore,
    TimeProvider timeProvider)
{
    public async Task<bool> MarkAsExpiredAsync(Guid passId, CancellationToken cancellationToken = default)
    {
        var pass = await repository.GetByIdAsync(passId, cancellationToken);
        if (pass is null)
        {
            return false;
        }

        if (await outboxReader.ExistsAsync("PassExpired", passId, cancellationToken))
        {
            return true;
        }

        var now = timeProvider.GetUtcNow();
        pass.MarkAsExpired(now);

        var payload = JsonSerializer.Serialize(new { @event = "PassExpired", id = pass.Id, customerId = pass.CustomerId, occurredAt = now });
        var messageId = await outboxStore.AddAsync("PassExpired", pass.Id, payload, cancellationToken);
        await sagaStore.CreateAsync(messageId, SagaStatus.Started, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
