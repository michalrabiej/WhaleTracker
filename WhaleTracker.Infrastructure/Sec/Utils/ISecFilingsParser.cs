namespace WhaleTracker.Infrastructure.Sec.Utils;

using Models;

public interface ISecFilingsParser
{
    List<Form4Filing> ParseRecentForm4Filings(string json, string cik, int daysBack = 30);   
}