namespace EvolutionaryArchitecture.Fitnet.Passes.MarkPassAsExpired;

using Application;
using Passes;

internal static class MarkPassAsExpiredEndpoint
{
    internal static void MapMarkPassAsExpired(this IEndpointRouteBuilder app) =>
        app.MapPatch(
            PassesApiPaths.MarkPassAsExpired,
            async (Guid id, IPassesService passesService, CancellationToken cancellationToken) =>
            {
                var found = await passesService.MarkAsExpiredAsync(id, cancellationToken);
                return found ? Results.NoContent() : Results.NotFound();
            })
            .WithSummary("Marks pass which expired")
            .WithDescription("This endpoint is used to mark expired pass. Based on that it is possible to offer new contract to customer.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status500InternalServerError);
}
