namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public interface ISagaStateStore
{
    Task CreateAsync(Guid correlationId, SagaStatus status, CancellationToken cancellationToken = default);
    Task<SagaStatus?> GetStatusAsync(Guid correlationId, CancellationToken cancellationToken = default);
    Task UpdateStatusAsync(Guid correlationId, SagaStatus status, CancellationToken cancellationToken = default);
}
