namespace WhaleTracker.Infrastructure.Sec.Utils;

using Common;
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

            // ✅ Sprawdź zagnieżdżoną strukturę
            if (data?.Filings?.Recent == null)
            {
                _logger.LogWarning("No recent filings found in JSON for CIK {Cik}", cik);
                return form4Filings;
            }

            var recent = data.Filings.Recent;
            var cutoffDate = DateTime.UtcNow.AddDays(-daysBack);

            // ✅ Sprawdź czy tablice mają dane
            if (recent.Form.Length == 0)
            {
                _logger.LogWarning("Empty filings array for CIK {Cik}", cik);
                return form4Filings;
            }

            // ✅ Iteruj przez wszystkie filingi
            for (var i = 0; i < recent.Form.Length; i++)
            {
                // Sprawdź czy to Form 4
                if (recent.Form[i] != "4" && recent.Form[i] != "3" && recent.Form[i] != "13F-HR") 
                    continue;

                // Sprawdź czy data jest prawidłowa
                if (!DateTime.TryParse(recent.FilingDate[i], out var filingDate)) 
                {
                    _logger.LogWarning(
                        "Invalid filing date '{Date}' for CIK {Cik} at index {Index}",
                        recent.FilingDate[i],
                        cik,
                        i);
                    continue;
                }

                form4Filings.Add(new Form4Filing
                {
                    AccessionNumber = recent.AccessionNumber[i],
                    FilingDate = filingDate,
                    Cik = cik
                });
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
        catch (IndexOutOfRangeException ex)
        {
            _logger.LogError(ex, "Array index out of range for CIK {Cik}", cik);
            throw new InvalidOperationException($"Inconsistent array lengths in SEC JSON for CIK {cik}", ex);
        }

        return form4Filings.OrderByDescending(f => f.FilingDate).ToList();
    }
}
