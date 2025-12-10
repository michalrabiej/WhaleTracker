namespace WhaleTracker.Infrastructure.Sec.Utils;

using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Domain.Money;
using Domain.Transaction;
using Models;

internal class Form4Parser : IForm4Parser
{
    private readonly ILogger<Form4Parser> _logger;

    public Form4Parser(ILogger<Form4Parser> logger)
    {
        _logger = logger;
    }

    public List<Transaction> ParseForm4Xml(string xmlContent, Form4Filing? filing)
    {
        var transactions = new List<Transaction>();

        try
        {
            // Wyciągnij XML z SGML document
            var cleanXml = ExtractXmlFromSgml(xmlContent);
            if (string.IsNullOrEmpty(cleanXml))
            {
                _logger.LogWarning("No XML found in Form 4 {Accession}", filing?.AccessionNumber);
                return transactions;
            }

            var doc = XDocument.Parse(cleanXml);
            var ns = doc.Root?.Name.Namespace ?? XNamespace.None;

            // Pobierz podstawowe informacje
            var ticker = ExtractTicker(doc, ns);
            var insiderName = ExtractInsiderName(doc, ns);
            var institutionName = GetInstitutionName(filing?.Cik);
            var secUrl = SecUrlBuilder.BuildViewerUrl(filing.Cik, filing.AccessionNumber);

            // Parsuj transakcje
            var transactionElements = doc.Descendants(ns + "nonDerivativeTransaction");

            foreach (var element in transactionElements)
            {
                try
                {
                    var transaction = ParseTransactionElement(
                        element,
                        ns,
                        institutionName,
                        ticker,
                        insiderName,
                        filing.FilingDate,
                        secUrl
                    );

                    if (transaction != null)
                    {
                        transactions.Add(transaction);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "Failed to parse transaction in Form 4 {Accession}",
                        filing.AccessionNumber);
                }
            }

            _logger.LogInformation(
                "Parsed {Count} transactions from Form 4 {Accession}",
                transactions.Count,
                filing.AccessionNumber
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing Form 4 XML {Accession}", filing.AccessionNumber);
        }

        return transactions;
    }

    private static string ExtractXmlFromSgml(string content)
    {
        var xmlStart = content.IndexOf("<?xml", StringComparison.Ordinal);
        if (xmlStart == -1)
        {
            xmlStart = content.IndexOf("<ownershipDocument", StringComparison.Ordinal);
        }

        if (xmlStart == -1) return string.Empty;

        var xmlContent = content.Substring(xmlStart);
        var xmlEnd = xmlContent.IndexOf("</ownershipDocument>", StringComparison.Ordinal);

        if (xmlEnd != -1)
        {
            xmlContent = xmlContent.Substring(0, xmlEnd + "</ownershipDocument>".Length);
        }

        return xmlContent;
    }

    private static string ExtractTicker(XDocument doc, XNamespace ns)
    {
        return doc.Descendants(ns + "issuerTradingSymbol")
            .FirstOrDefault()?.Value ?? "UNKNOWN";
    }

    private static string ExtractInsiderName(XDocument doc, XNamespace ns)
    {
        return doc.Descendants(ns + "rptOwnerName")
            .FirstOrDefault()?.Value ?? "Unknown Insider";
    }

    private Transaction? ParseTransactionElement(
        XElement element,
        XNamespace ns,
        string institutionName,
        string ticker,
        string insiderName,
        DateTime filingDate,
        string secUrl)
    {
        var transactionCode = element
            .Descendants(ns + "transactionCode")
            .FirstOrDefault()?.Value;

        // Tylko zakupy i nagrody
        if (transactionCode != "P" && transactionCode != "A")
        {
            return null;
        }

        var shares = ParseShares(element, ns);
        if (!shares.HasValue)
        {
            return null;
        }

        var price = ParsePrice(element, ns);
        var transactionDate = ParseTransactionDate(element, ns, filingDate);

        return Transaction.Create(
            institution: institutionName,
            ticker: ticker,
            insiderName: insiderName,
            shares: shares.Value,
            price: price,
            type: MapTransactionType(transactionCode),
            transactionDate: transactionDate,
            filingDate: filingDate,
            secUrl: secUrl
        );
    }

    private decimal? ParseShares(XElement element, XNamespace ns)
    {
        var sharesValue = element
            .Descendants(ns + "transactionShares")
            .Descendants(ns + "value")
            .FirstOrDefault()?.Value;

        if (!string.IsNullOrEmpty(sharesValue) && decimal.TryParse(sharesValue, out var shares)) return shares;
        _logger.LogWarning("Invalid shares value in transaction");
        return null;

    }

    private static Money? ParsePrice(XElement element, XNamespace ns)
    {
        var priceValue = element
            .Descendants(ns + "transactionPricePerShare")
            .Descendants(ns + "value")
            .FirstOrDefault()?.Value;

        if (!string.IsNullOrEmpty(priceValue) && decimal.TryParse(priceValue, out var priceAmount))
        {
            return Money.FromUsd(priceAmount);
        }

        return null;
    }

    private static DateTime ParseTransactionDate(XElement element, XNamespace ns, DateTime fallbackDate)
    {
        var dateValue = element
            .Descendants(ns + "transactionDate")
            .Descendants(ns + "value")
            .FirstOrDefault()?.Value;

        return !string.IsNullOrEmpty(dateValue) && DateTime.TryParse(dateValue, out var date)
            ? date
            : fallbackDate;
    }

    private static TransactionType MapTransactionType(string code) => code switch
    {
        "P" => TransactionType.Purchase,
        "S" => TransactionType.Sale,
        "A" => TransactionType.Award,
        "G" => TransactionType.Gift,
        _ => throw new ArgumentException($"Unknown transaction code: {code}")
    };

    private static string GetInstitutionName(string cik) => cik switch
    {
        "0001086364" => "BlackRock",
        "0000102909" => "Vanguard",
        "0001067983" => "State Street",
        _ => "Unknown"
    };
}