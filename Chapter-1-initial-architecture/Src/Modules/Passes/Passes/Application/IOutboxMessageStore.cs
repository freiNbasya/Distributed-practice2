namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public interface IOutboxMessageStore
{
    Task<Guid> AddAsync(string type, Guid correlationId, string payload, CancellationToken cancellationToken = default);
}
