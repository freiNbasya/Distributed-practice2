namespace EvolutionaryArchitecture.Fitnet.Passes.Application;

public sealed class GetAllPassesService(IPassRepository repository)
{
    public async Task<GetAllPassesResult> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var passes = await repository.GetAllAsync(cancellationToken);
        var dtos = passes.Select(p => new PassDto(p.Id, p.CustomerId)).ToList();
        return new GetAllPassesResult(dtos);
    }
}
