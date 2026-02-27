namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

internal sealed class OutboxMessage
{
    public Guid Id { get; init; }
    public string Type { get; init; } = string.Empty;
    public Guid CorrelationId { get; init; }
    public string Payload { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ProcessedAt { get; set; }
}
