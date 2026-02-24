namespace EvolutionaryArchitecture.Fitnet.Passes;

using Application;
using EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

internal static class PassesModule
{
    internal static IServiceCollection AddPasses(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPassesInfrastructure(configuration);
        services.AddScoped<IPassEventPublisher, PassEventPublisher>();

        return services;
    }

    internal static IApplicationBuilder UsePasses(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UsePassesInfrastructure();
        return applicationBuilder;
    }
}
