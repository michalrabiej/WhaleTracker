namespace WhaleTracker.Domain.Transaction;

using Money;

public class Transaction
{
    public Guid Id { get; private set; }
    public string? Institution { get; private set; }
    public string Ticker { get; private set; } = null!;
    public string? InsiderName { get; private set; }
    public decimal Shares { get; private set; }
    public Money Price { get; private set; } = null!;
    public TransactionType Type { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public DateTime FilingDate { get; private set; }
    public string SecUrl { get; private set; } = null!;
    public bool IsNotified { get; private set; }

    private Transaction() { } // EF Core

    public static Transaction Create(
        string institution,
        string ticker,
        string insiderName,
        decimal shares,
        Money price,
        TransactionType type,
        DateTime transactionDate,
        DateTime filingDate,
        string secUrl)
    {
        if (string.IsNullOrWhiteSpace(ticker))
            throw new ArgumentException("Ticker cannot be empty", nameof(ticker));
        
        if (shares <= 0)
            throw new ArgumentException("Shares must be positive", nameof(shares));

        return new Transaction
        {
            Id = Guid.NewGuid(),
            Institution = institution,
            Ticker = ticker,
            InsiderName = insiderName,
            Shares = shares,
            Price = price,
            Type = type,
            TransactionDate = transactionDate,
            FilingDate = filingDate,
            SecUrl = secUrl,
            IsNotified = false
        };
    }

    public void MarkAsNotified()
    {
        IsNotified = true;
    }

    public decimal GetTotalValue()
    {
        return Price?.Amount * Shares ?? 0;
    }
}