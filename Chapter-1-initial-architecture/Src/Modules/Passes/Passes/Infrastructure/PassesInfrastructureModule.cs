namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class PassesInfrastructureModule
{
    public static IServiceCollection AddPassesInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<PassesPersistenceOptions>()
            .Bind(configuration.GetSection(PassesPersistenceOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddDbContext<PassesPersistence>((serviceProvider, options) =>
        {
            var persistenceOptions = serviceProvider.GetRequiredService<IOptions<PassesPersistenceOptions>>();
            var connectionString = persistenceOptions.Value.Passes;
            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IPassRepository, PassRepository>();
        services.AddScoped<RegisterPassService>();
        services.AddScoped<MarkPassAsExpiredService>();
        services.AddScoped<GetAllPassesService>();
        services.AddScoped<IPassesService, PassesService>();

        return services;
    }

    public static IApplicationBuilder UsePassesInfrastructure(this IApplicationBuilder applicationBuilder)
    {
        using var scope = applicationBuilder.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<PassesPersistence>();
        context.Database.EnsureCreated();
        return applicationBuilder;
    }
}
