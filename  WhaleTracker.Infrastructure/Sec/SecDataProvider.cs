namespace WhaleTracker.Infrastructure.Sec;

using Microsoft.Extensions.Logging;
using Application.Interfaces;
using Domain.Transaction;
using Utils;

public class SecDataProvider : ISecDataProvider
{
    private readonly ISecApiClient _secApiClient;
    private readonly ISecFilingsParser _secFilingsParser;
    private readonly IForm4Parser _form4Parser;
    private readonly ILogger<SecDataProvider> _logger;

    public SecDataProvider(
        ISecApiClient secApiClient,
        ISecFilingsParser secFilingsParser,
        IForm4Parser form4Parser,
        ILogger<SecDataProvider> logger)
    {
        _secApiClient = secApiClient;
        _secFilingsParser = secFilingsParser;
        _form4Parser = form4Parser;
        _logger = logger;
    }

    public async Task<IEnumerable<Transaction>> FetchRecentTransactionsAsync(
        string cik, 
        CancellationToken cancellationToken = default)
    {
        var allTransactions = new List<Transaction>();

        try
        {
            _logger.LogInformation($"Fetching recent transactions from cik: {cik}");

            var submissionsJson = await _secApiClient.GetSubmissionsJsonAsync(cik, cancellationToken);

            var form4Filings = _secFilingsParser.ParseRecentForm4Filings(submissionsJson, cik);

            foreach (var filing in form4Filings)
            {
                var form4Xml =
                    await _secApiClient.GetForm4XmlAsync(filing.Cik, filing.AccessionNumber, cancellationToken);

                var transactions = _form4Parser.ParseForm4Xml(form4Xml, filing);
                allTransactions.AddRange(transactions);
            }

            _logger.LogInformation("Fetched {Count} transactions for CIK {Cik}", allTransactions.Count, cik);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching recent transactions for CIK {Cik}",cik);
            throw;
        }
        return allTransactions;
    }
}