namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

internal sealed class SagaState
{
    public Guid SagaId { get; init; }
    public Guid CorrelationId { get; init; }
    public SagaStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }
}
