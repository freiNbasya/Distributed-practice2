namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Application;
using Microsoft.EntityFrameworkCore;

internal sealed class OutboxMessageReader(PassesPersistence context, TimeProvider timeProvider) : IOutboxMessageReader
{
    public async Task<IReadOnlyList<OutboxMessageDto>> GetUnprocessedAsync(int limit, CancellationToken cancellationToken = default)
    {
        var messages = await context.OutboxMessages
            .AsNoTracking()
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.CreatedAt)
            .Take(limit)
            .Select(m => new OutboxMessageDto(m.Id, m.Type, m.Payload))
            .ToListAsync(cancellationToken);
        return messages;
    }

    public async Task<bool> ExistsAsync(string type, Guid correlationId, CancellationToken cancellationToken = default) =>
        await context.OutboxMessages.AnyAsync(m => m.Type == type && m.CorrelationId == correlationId, cancellationToken);

    public async Task MarkAsProcessedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var message = await context.OutboxMessages.FindAsync([id], cancellationToken);
        if (message is not null)
        {
            message.ProcessedAt = timeProvider.GetUtcNow();
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
