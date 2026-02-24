namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

using Domain;

public sealed class RegisterPassService(IPassRepository repository, IPassEventPublisher eventPublisher)
{
    public async Task RegisterPassAsync(Guid customerId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
    {
        var pass = Pass.Register(customerId, from, to);
        await repository.AddAsync(pass, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await eventPublisher.PublishPassRegisteredAsync(pass.Id, cancellationToken);
    }
}
