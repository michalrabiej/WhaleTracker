namespace WhaleTracker.Infrastructure.Sec.HttpClient;

using System.Net;
using Microsoft.Extensions.Logging;
using Application.Interfaces;
using Utils;
using System.Net.Http;

internal class SecApiClient(
    HttpClient httpClient,
    SecRateLimiter rateLimiter,
    ILogger<SecApiClient> logger)
    : ISecApiClient
{
    public async Task<string> GetSubmissionsJsonAsync(
        string cik, 
        CancellationToken cancellationToken = default)
    {
        await rateLimiter.WaitAsync(cancellationToken);

        var url = SecUrlBuilder.BuildSubmissionsUrl(cik);
        logger.LogDebug("Fetching submissions from: {Url}", url);

        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.TooManyRequests)
        {
            logger.LogWarning("Rate limited by SEC for CIK {Cik}. Retrying...", cik);
            return await GetSubmissionsJsonAsync(cik, cancellationToken); // Retry once
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP error fetching submissions for CIK {Cik}", cik);
            throw new InvalidOperationException($"Failed to fetch submissions for CIK {cik}", ex);
        }
    }

    public async Task<string> GetForm4XmlAsync(
        string cik, 
        string accessionNumber, 
        CancellationToken cancellationToken = default)
    {
        await rateLimiter.WaitAsync(cancellationToken);

        var url = SecUrlBuilder.BuildForm4XmlUrl(cik, accessionNumber);
        logger.LogDebug("Fetching Form 4 XML from: {Url}", url);

        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "HTTP error fetching Form 4 {Accession}", accessionNumber);
            throw new InvalidOperationException($"Failed to fetch Form 4 {accessionNumber}", ex);
        }
    }
}