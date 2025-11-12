namespace WhaleTracker.Infrastructure;

using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Application.Interfaces;
using BackgroundJobs;
using Notifications.DiscordNotifier;
using Persistence;
using Sec;
using WhaleTracker.Infrastructure.Sec.HttpClient;
using Sec.Utils;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSecServices();

        services.AddSingleton<INotificationService, DiscordNotificationService>();

        services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();

        services.AddScoped<MonitoringBackgroundJob>();

        services.AddHangfire(config => config.UseMemoryStorage());
        services.AddHangfireServer();
        services.AddDiscordService();
        
        return services;
    }

    private static IServiceCollection AddSecServices(this IServiceCollection services)
    {
        services.AddSingleton<SecRateLimiter>();
        
        services.AddHttpClient<ISecApiClient, SecApiClient>()
            .ConfigureHttpClient(client =>
            {
                client.DefaultRequestHeaders.Add("User-Agent",
                    "WhaleTracker/1.0; example@gmail.com");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });

        services.AddTransient<ISecFilingsParser, SecFilingsParser>();
        services.AddTransient<IForm4Parser, Form4Parser>();

        services.AddScoped<ISecDataProvider, SecDataProvider>();
        
        return services; 
    }

    private static IServiceCollection AddDiscordService(this IServiceCollection services)
    {
        services.AddHttpClient<DiscordWebhookClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.Add("User-Agent", "WhaleTracker/1.0");
        });
        
        services.AddSingleton<INotificationService, DiscordNotificationService>();
        
        return services;
    }
    
}