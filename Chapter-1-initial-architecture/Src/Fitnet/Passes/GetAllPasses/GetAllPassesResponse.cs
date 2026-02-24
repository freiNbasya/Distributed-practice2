namespace EvolutionaryArchitecture.Fitnet.Passes.GetAllPasses;

using Application;

internal record GetAllPassesResponse(IReadOnlyCollection<PassDto> Passes)
{
    internal static GetAllPassesResponse Create(IReadOnlyCollection<PassDto> passes) => new(passes);
}