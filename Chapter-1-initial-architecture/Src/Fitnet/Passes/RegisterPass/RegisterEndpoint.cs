namespace EvolutionaryArchitecture.Fitnet.Passes.RegisterPass;

using Application;
using Contracts.SignContract.Events;
using EvolutionaryArchitecture.Fitnet.Common.Events;

internal sealed class ContractSignedEventHandler(IPassesService passesService)
    : IIntegrationEventHandler<ContractSignedEvent>
{
    public Task Handle(ContractSignedEvent @event, CancellationToken cancellationToken) =>
        passesService.RegisterPassAsync(
            @event.ContractCustomerId,
            @event.SignedAt,
            @event.ExpireAt,
            cancellationToken);
}
