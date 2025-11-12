using WhaleTracker.Infrastructure.Common;

namespace WhaleTracker.Infrastructure.Sec.Utils;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Models;

internal class SecFilingsParser : ISecFilingsParser
{
    private readonly ILogger<SecFilingsParser> _logger;

    public SecFilingsParser(ILogger<SecFilingsParser> logger)
    {
        _logger = logger;
    }

    public List<Form4Filing> ParseRecentForm4Filings(string json, string cik, int daysBack = 7)
    {
        var form4Filings = new List<Form4Filing>();

        try
        {
            var data = json.DeserializeWithDefaults<SecSubmissionsResponse>();

            if (data?.Recent == null)
            {
                _logger.LogWarning("No recent filings found in JSON for CIK {Cik}", cik);
                return form4Filings;
            }

            var cutoffDate = DateTime.UtcNow.AddDays(-daysBack);

            for (var i = 0; i < data.Recent.Form.Length; i++)
            {
                if (data.Recent.Form[i] != "4") continue;

                if (!DateTime.TryParse(data.Recent.FilingDate[i], out var filingDate)) continue;
                if (filingDate >= cutoffDate)
                {
                    form4Filings.Add(new Form4Filing
                    {
                        AccessionNumber = data.Recent.AccessionNumber[i],
                        FilingDate = filingDate,
                        Cik = cik
                    });
                }
            }

            _logger.LogInformation(
                "Found {Count} Form 4 filings in last {Days} days for CIK {Cik}",
                form4Filings.Count,
                daysBack,
                cik
            );
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error for CIK {Cik}", cik);
            throw new InvalidOperationException($"Failed to parse SEC JSON for CIK {cik}", ex);
        }

        return form4Filings.OrderByDescending(f => f.FilingDate).ToList();
    }
}