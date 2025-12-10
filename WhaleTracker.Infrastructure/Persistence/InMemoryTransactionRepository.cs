using WhaleTracker.Application.Interfaces;
using WhaleTracker.Domain.Transaction;

namespace WhaleTracker.Infrastructure.Persistence;

public class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<Transaction?> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _transactions.FirstOrDefault(t => t.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<Transaction>> GetUnnotifiedAsync(
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _transactions.Where(t => !t.IsNotified).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> ExistsAsync(
        string secUrl, 
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            return _transactions.Any(t => t.SecUrl == secUrl);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task AddAsync(
        Transaction transaction, 
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            _transactions.Add(transaction);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task UpdateAsync(
        Transaction transaction, 
        CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var existing = _transactions.FirstOrDefault(t => t.Id == transaction.Id);
            if (existing != null)
            {
                _transactions.Remove(existing);
                _transactions.Add(transaction);
            }
        }
        finally
        {
            _lock.Release();
        }
    }
}