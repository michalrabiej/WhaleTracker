namespace WhaleTracker.Domain.Money;

public class Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }

    public Money(decimal amount, string currency = "USD")
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        
        Amount = amount;
        Currency = currency;
    }
    
    public static Money FromUsd(decimal amount) => new(amount, "USD");
}