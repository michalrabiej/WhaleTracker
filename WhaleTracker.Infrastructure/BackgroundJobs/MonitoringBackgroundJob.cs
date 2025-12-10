namespace WhaleTracker.Infrastructure.BackgroundJobs;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Application.Institutions;

public class MonitoringBackgroundJob(
    IServiceProvider serviceProvider,
    ILogger<MonitoringBackgroundJob> logger)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Background job triggered");
        
        using var scope = serviceProvider.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<MonitorInstitutionsUseCase>();
        
        await useCase.ExecuteAsync(cancellationToken);
    }
}