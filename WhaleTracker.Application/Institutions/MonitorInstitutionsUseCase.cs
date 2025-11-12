namespace WhaleTracker.Application.Institutions;

using Microsoft.Extensions.Logging;
using System.Net;
using Interfaces;
using Domain.Institution;
using Domain.Transaction;

public record MonitoringError(
    Institution Institution, 
    Exception Exception, 
    HttpStatusCode? StatusCode = null,
    string? Details = null);

public class MonitorInstitutionsUseCase(
    ISecDataProvider secDataProvider,
    ITransactionRepository repository,
    INotificationService notificationService,
    ILogger<MonitorInstitutionsUseCase> logger)
{
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting institutional monitoring...");

        var institutions = Enum.GetValues<Institution>();
        var newTransactions = new List<Transaction>();
        var errors = new List<MonitoringError>();

        foreach (var institution in institutions)
        {
            try
            {
                var cik = institution.GetCik();
                logger.LogInformation("Checking {Institution} (CIK: {Cik})", institution, cik);

                var transactions = await secDataProvider.FetchRecentTransactionsAsync(
                    cik, cancellationToken);

                foreach (var transaction in transactions)
                {
                    if (await repository.ExistsAsync(transaction.SecUrl, cancellationToken))
                    {
                        logger.LogDebug("Transaction already exists: {Url}", transaction.SecUrl);
                        continue;
                    }

                    await repository.AddAsync(transaction, cancellationToken);
                    newTransactions.Add(transaction);

                    logger.LogInformation(
                        "New transaction: {Institution} - {Ticker} - {Shares} shares",
                        transaction.Institution, transaction.Ticker, transaction.Shares
                    );
                }

                // Rate limiting
                await Task.Delay(1000, cancellationToken);
            }
            catch (HttpRequestException httpEx)
            {
                var error = new MonitoringError(
                    institution,
                    httpEx,
                    httpEx.StatusCode,
                    $"HTTP {httpEx.StatusCode}: {httpEx.Message}"
                );
                
                logger.LogError(
                    "Error monitoring {Institution}. Status: {Status}, Message: {Message}", 
                    institution, 
                    error.StatusCode, 
                    error.Details);
                    
                errors.Add(error);
            }
            catch (Exception ex)
            {
                var error = new MonitoringError(
                    institution,
                    ex,
                    null,
                    ex.Message
                );
                
                logger.LogError(ex, 
                    "Non-HTTP error monitoring {Institution}: {Message}", 
                    institution, 
                    ex.Message);
                    
                errors.Add(error);
            }
        }

        await SendNotificationsAsync(newTransactions, cancellationToken);

        logger.LogInformation(
            "Monitoring completed. Found {Count} new transactions. Failed institutions: ({Errors}).",
            newTransactions.Count,
            errors.Count);

        if (errors.Count > 0)
        {
            throw new AggregateException(
                "Failed to monitor some institutions",
                errors.Select(e => new Exception($"Failed to monitor: {e.Institution}: {e.Exception}, failed with error status: {e.StatusCode}")));
        }
    }

    private async Task SendNotificationsAsync(
        IEnumerable<Transaction> transactions,
        CancellationToken cancellationToken)
    {
        foreach (var transaction in transactions)
        {
            try
            {
                await notificationService.SendTransactionAlertAsync(transaction, cancellationToken);
                transaction.MarkAsNotified();
                await repository.UpdateAsync(transaction, cancellationToken);

                await Task.Delay(500, cancellationToken); // Rate limit
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Failed to send notification for transaction {Id}", transaction.Id);
            }
        }
    }
}