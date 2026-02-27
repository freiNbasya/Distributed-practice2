namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public interface IOutboxMessageReader
{
    Task<IReadOnlyList<OutboxMessageDto>> GetUnprocessedAsync(int limit, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string type, Guid correlationId, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(Guid id, CancellationToken cancellationToken = default);
}
