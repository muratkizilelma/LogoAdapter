namespace LogoAdapter.Api.Infrastructure.Concurrency;

public class LogoSemaphore
{
    private readonly SemaphoreSlim _semaphore;
    private readonly int _timeoutSeconds;

    public LogoSemaphore(int maxConcurrency, int timeoutSeconds = 30)
    {
        _semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
        _timeoutSeconds = timeoutSeconds;
    }

    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken = default)
    {
        var acquired = await _semaphore.WaitAsync(TimeSpan.FromSeconds(_timeoutSeconds), cancellationToken);
        
        if (!acquired)
        {
            throw new TimeoutException($"Logo semaphore bekleme süresi ({_timeoutSeconds}s) aşıldı");
        }

        try
        {
            return await operation();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public int CurrentCount => _semaphore.CurrentCount;
}
