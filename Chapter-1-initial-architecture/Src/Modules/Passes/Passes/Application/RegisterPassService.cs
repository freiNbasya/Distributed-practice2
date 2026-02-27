namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

using System.Text.Json;
using Domain;

public sealed class RegisterPassService(
    IPassRepository repository,
    IOutboxMessageStore outboxStore,
    ISagaStateStore sagaStore)
{
    public async Task RegisterPassAsync(Guid customerId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
    {
        var pass = Pass.Register(customerId, from, to);
        await repository.AddAsync(pass, cancellationToken);

        var payload = JsonSerializer.Serialize(new { @event = "PassRegistered", id = pass.Id });
        var messageId = await outboxStore.AddAsync("PassRegistered", pass.Id, payload, cancellationToken);
        await sagaStore.CreateAsync(messageId, SagaStatus.Started, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);
    }
}
