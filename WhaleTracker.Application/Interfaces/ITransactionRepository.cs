namespace WhaleTracker.Application.Interfaces;

using Domain.Transaction;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Transaction>> GetUnnotifiedAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string secUrl, CancellationToken cancellationToken = default);
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default);
}