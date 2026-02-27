namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using System.Text.Json;
using Application;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

internal sealed class OutboxProcessorBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxProcessorBackgroundService> logger) : BackgroundService
{
    private const int BatchSize = 10;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing outbox messages");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task ProcessOutboxAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var reader = scope.ServiceProvider.GetRequiredService<IOutboxMessageReader>();
        var publisher = scope.ServiceProvider.GetRequiredService<IPassEventPublisher>();
        var sagaStore = scope.ServiceProvider.GetRequiredService<ISagaStateStore>();

        var messages = await reader.GetUnprocessedAsync(BatchSize, cancellationToken);
        foreach (var message in messages)
        {
            try
            {
                var status = await sagaStore.GetStatusAsync(message.Id, cancellationToken);
                if (status == Application.SagaStatus.Completed)
                {
                    await reader.MarkAsProcessedAsync(message.Id, cancellationToken);
                    continue;
                }

                await PublishMessageAsync(publisher, message, cancellationToken);
                await reader.MarkAsProcessedAsync(message.Id, cancellationToken);
                await sagaStore.UpdateStatusAsync(message.Id, Application.SagaStatus.Completed, cancellationToken);
                logger.LogInformation("Processed outbox message {MessageId} of type {Type}", message.Id, message.Type);
            }
            catch (Exception ex)
            {
                var status = await sagaStore.GetStatusAsync(message.Id, cancellationToken);
                if (status != Application.SagaStatus.Completed)
                {
                    await sagaStore.UpdateStatusAsync(message.Id, Application.SagaStatus.Failed, cancellationToken);
                }
                logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
            }
        }
    }

    private static async Task PublishMessageAsync(IPassEventPublisher publisher, OutboxMessageDto message, CancellationToken cancellationToken)
    {
        var json = JsonDocument.Parse(message.Payload);
        var root = json.RootElement;

        switch (message.Type)
        {
            case "PassRegistered":
                var passId = root.GetProperty("id").GetGuid();
                await publisher.PublishPassRegisteredAsync(passId, cancellationToken);
                break;
            case "PassExpired":
                var id = root.GetProperty("id").GetGuid();
                var customerId = root.GetProperty("customerId").GetGuid();
                var occurredAt = root.GetProperty("occurredAt").GetDateTimeOffset();
                await publisher.PublishPassExpiredAsync(id, customerId, occurredAt, cancellationToken);
                break;
            default:
                throw new InvalidOperationException($"Unknown outbox message type: {message.Type}");
        }
    }
}
