namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public sealed record OutboxMessageDto(Guid Id, string Type, string Payload);
