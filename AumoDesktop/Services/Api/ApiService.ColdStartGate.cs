using System;
using System.Threading;
using System.Threading.Tasks;

namespace AumoDesktop.Services.Api;

public partial class ApiService : IDisposable
{
    private readonly SemaphoreSlim _coldStartGate = new(1, 1);
    private DateTimeOffset _lastReadyAt = DateTimeOffset.MinValue;
    private static readonly TimeSpan ReadyCacheWindow = TimeSpan.FromSeconds(30);

    public event Action<BackendWarmupState, string>? WarmupStateChanged;

    public enum BackendWarmupState
    {
        Checking,
        Ready,
        Failed
    }

    public async Task EnsureBackendReadyAsync(string healthEndpoint = "health", CancellationToken ct = default)
    {
        if (DateTimeOffset.UtcNow - _lastReadyAt < ReadyCacheWindow)
        {
            return;
        }

        await _coldStartGate.WaitAsync(ct);
        try
        {
            // Double-check setelah masuk gate (request sebelumnya mungkin baru saja sukses)
            if (DateTimeOffset.UtcNow - _lastReadyAt < ReadyCacheWindow)
            {
                return;
            }

            WarmupStateChanged?.Invoke(BackendWarmupState.Checking, "Memeriksa / membangunkan server...");

            var ready = await WaitForServerReadyAsync(
                healthEndpoint: healthEndpoint,
                maxAttempts: 6,
                onAttempt: (_, _, note) => WarmupStateChanged?.Invoke(BackendWarmupState.Checking, note),
                ct: ct);

            if (ready)
            {
                _lastReadyAt = DateTimeOffset.UtcNow;
                WarmupStateChanged?.Invoke(BackendWarmupState.Ready, "Terhubung");
            }
            else
            {
                WarmupStateChanged?.Invoke(BackendWarmupState.Failed, "Terputus");
            }
        }
        finally
        {
            _coldStartGate.Release();
        }
    }

    public void InvalidateBackendReadyCache()
        => _lastReadyAt = DateTimeOffset.MinValue;

    public void Dispose() => throw new NotImplementedException();
}