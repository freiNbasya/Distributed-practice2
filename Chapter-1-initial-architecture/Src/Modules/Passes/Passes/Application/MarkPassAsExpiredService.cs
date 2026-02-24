namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public sealed class MarkPassAsExpiredService(
    IPassRepository repository,
    IPassEventPublisher eventPublisher,
    TimeProvider timeProvider)
{
    public async Task<bool> MarkAsExpiredAsync(Guid passId, CancellationToken cancellationToken = default)
    {
        var pass = await repository.GetByIdAsync(passId, cancellationToken);
        if (pass is null)
        {
            return false;
        }

        var now = timeProvider.GetUtcNow();
        pass.MarkAsExpired(now);
        await repository.SaveChangesAsync(cancellationToken);
        await eventPublisher.PublishPassExpiredAsync(pass.Id, pass.CustomerId, now, cancellationToken);
        return true;
    }
}
