namespace EvolutionaryArchitecture.Fitnet.Passes.Infrastructure;

using Application;
using Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class PassesInfrastructureModule
{
    public static IServiceCollection AddPassesInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabase(configuration);

        services.AddScoped<IPassRepository, PassRepository>();
        services.AddScoped<IOutboxMessageStore, OutboxMessageStore>();
        services.AddScoped<IOutboxMessageReader, OutboxMessageReader>();
        services.AddScoped<ISagaStateStore, SagaStateStore>();
        services.AddHostedService<OutboxProcessorBackgroundService>();
        services.AddScoped<RegisterPassService>();
        services.AddScoped<MarkPassAsExpiredService>();
        services.AddScoped<GetAllPassesService>();
        services.AddScoped<IPassesService, PassesService>();

        return services;
    }

    public static IApplicationBuilder UsePassesInfrastructure(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.UseDatabase();
        return applicationBuilder;
    }
}
