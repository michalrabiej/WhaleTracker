namespace WhaleTracker.Application.Interfaces;

using Domain.Transaction;

public interface INotificationService
{
    Task SendTransactionAlertAsync(Transaction transaction, CancellationToken cancellationToken = default);
}