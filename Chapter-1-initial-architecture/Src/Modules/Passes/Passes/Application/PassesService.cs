namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

/// <summary>
/// Facade that delegates to the module's use cases. Single public entry point for the Passes module.
/// </summary>
public sealed class PassesService(
    RegisterPassService registerPassService,
    MarkPassAsExpiredService markPassAsExpiredService,
    GetAllPassesService getAllPassesService) : IPassesService
{
    public Task RegisterPassAsync(Guid customerId, DateTimeOffset from, DateTimeOffset validTo, CancellationToken cancellationToken = default) =>
        registerPassService.RegisterPassAsync(customerId, from, validTo, cancellationToken);

    public Task<bool> MarkAsExpiredAsync(Guid passId, CancellationToken cancellationToken = default) =>
        markPassAsExpiredService.MarkAsExpiredAsync(passId, cancellationToken);

    public Task<GetAllPassesResult> GetAllAsync(CancellationToken cancellationToken = default) =>
        getAllPassesService.GetAllAsync(cancellationToken);
}
