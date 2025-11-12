namespace WhaleTracker.Infrastructure.Sec.Utils;

internal class SecRateLimiter
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private DateTime _lastRequestTime = DateTime.MinValue;
    private readonly TimeSpan _minDelay;

    public SecRateLimiter(int requestsPerSecond = 5)
    {
        _minDelay = TimeSpan.FromMilliseconds(1000.0 / requestsPerSecond);
    }

    public async Task WaitAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var timeSinceLastRequest = DateTime.UtcNow - _lastRequestTime;
            if (timeSinceLastRequest < _minDelay)
            {
                var delay = _minDelay - timeSinceLastRequest;
                await Task.Delay(delay, cancellationToken);
            }
            _lastRequestTime = DateTime.UtcNow;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}