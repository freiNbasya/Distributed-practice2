namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

/// <summary>
/// Public entry point (facade) for the Passes module. Other parts of the system should use this service only.
/// </summary>
public interface IPassesService
{
    Task RegisterPassAsync(Guid customerId, DateTimeOffset from, DateTimeOffset validTo, CancellationToken cancellationToken = default);
    Task<bool> MarkAsExpiredAsync(Guid passId, CancellationToken cancellationToken = default);
    Task<GetAllPassesResult> GetAllAsync(CancellationToken cancellationToken = default);
}
