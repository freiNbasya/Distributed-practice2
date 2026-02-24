namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public interface IPassEventPublisher
{
    Task PublishPassRegisteredAsync(Guid passId, CancellationToken cancellationToken = default);
    Task PublishPassExpiredAsync(Guid passId, Guid customerId, DateTimeOffset occurredAt, CancellationToken cancellationToken = default);
}
