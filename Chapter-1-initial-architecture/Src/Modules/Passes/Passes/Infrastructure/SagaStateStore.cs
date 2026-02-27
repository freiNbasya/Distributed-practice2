namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Application;
using Microsoft.EntityFrameworkCore;

internal sealed class SagaStateStore(PassesPersistence context, TimeProvider timeProvider) : ISagaStateStore
{
    public Task CreateAsync(Guid correlationId, Application.SagaStatus status, CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow();
        var saga = new SagaState
        {
            SagaId = Guid.NewGuid(),
            CorrelationId = correlationId,
            Status = MapStatus(status),
            CreatedAt = now,
            UpdatedAt = now
        };
        context.SagaStates.Add(saga);
        return Task.CompletedTask;
    }

    public async Task<Application.SagaStatus?> GetStatusAsync(Guid correlationId, CancellationToken cancellationToken = default)
    {
        var saga = await context.SagaStates
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CorrelationId == correlationId, cancellationToken);
        return saga is null ? null : MapToApplication(saga.Status);
    }

    public async Task UpdateStatusAsync(Guid correlationId, Application.SagaStatus status, CancellationToken cancellationToken = default)
    {
        var saga = await context.SagaStates
            .FirstOrDefaultAsync(s => s.CorrelationId == correlationId, cancellationToken);
        if (saga is not null)
        {
            saga.Status = MapStatus(status);
            saga.UpdatedAt = timeProvider.GetUtcNow();
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static Application.SagaStatus MapToApplication(SagaStatus status) => status switch
    {
        SagaStatus.Started => Application.SagaStatus.Started,
        SagaStatus.Completed => Application.SagaStatus.Completed,
        SagaStatus.Failed => Application.SagaStatus.Failed,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };

    private static SagaStatus MapStatus(Application.SagaStatus status) => status switch
    {
        Application.SagaStatus.Started => SagaStatus.Started,
        Application.SagaStatus.Completed => SagaStatus.Completed,
        Application.SagaStatus.Failed => SagaStatus.Failed,
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
    };
}
