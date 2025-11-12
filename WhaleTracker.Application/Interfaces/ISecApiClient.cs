namespace WhaleTracker.Application.Interfaces;

public interface ISecApiClient
{
    Task<string> GetSubmissionsJsonAsync(string cik, CancellationToken cancellationToken = default);
    Task<string> GetForm4XmlAsync(string cik, string accessionNumber, CancellationToken cancellationToken = default);
}