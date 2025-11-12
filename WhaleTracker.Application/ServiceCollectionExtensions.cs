namespace WhaleTracker.Application;

using Microsoft.Extensions.DependencyInjection;
using Institutions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationConfiguration(this IServiceCollection services)
    {
        services.AddScoped<MonitorInstitutionsUseCase>();
        
        return services;
    }
}