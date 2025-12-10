namespace WhaleTracker.Infrastructure.Sec.Models;

public class Form4Filing
{
    public string AccessionNumber { get; init; } = string.Empty;
    public DateTime FilingDate { get; init; }
    public string Cik { get; init; } = string.Empty;
}