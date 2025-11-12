namespace WhaleTracker.Application.Interfaces;

using Domain.Transaction;

public interface ISecDataProvider
{
    Task<IEnumerable<Transaction>> FetchRecentTransactionsAsync(string cik, CancellationToken cancellationToken = default);
}