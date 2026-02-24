namespace EvolutionaryArchitecture.Fitnet.Passes.GetAllPasses;

using Application;
using Passes;

internal static class GetAllPassesEndpoint
{
    internal static void MapGetAllPasses(this IEndpointRouteBuilder app) =>
        app.MapGet(PassesApiPaths.GetAll, async (IPassesService passesService, CancellationToken cancellationToken) =>
            {
                var result = await passesService.GetAllAsync(cancellationToken);
                var response = GetAllPassesResponse.Create(result.Passes);

                return Results.Ok(response);
            })
            .WithSummary("Returns all passes that exist in the system")
            .WithDescription("This endpoint is used to retrieve all existing passes.")
            .Produces<GetAllPassesResponse>()
            .Produces(StatusCodes.Status500InternalServerError);
}