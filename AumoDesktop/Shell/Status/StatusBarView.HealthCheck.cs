using System;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Services.Api;

namespace AumoDesktop.Shell.Status;

public sealed partial class StatusBarView
{
    public async Task<bool> CheckHealthAsync(
        ApiService apiService,
        string healthEndpoint = "health",
        int maxAttempts = 1,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(apiService);

        _pingCts?.Cancel();
        _pingCts?.Dispose();

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _pingCts = linkedCts;

        SetBackendRoute(_baseUrl, healthEndpoint);
        SetBackendStatus(BackendState.Connecting, _route, "Memeriksa");

        try
        {
            var ok = await apiService.CheckServerHealthCoreAsync(
                healthEndpoint,
                Math.Max(1, maxAttempts),
                onAttempt: (attempt, total, note) =>
                {
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        SetStatus(note);
                        if (total > 1)
                        {
                            SetBackendStatus(BackendState.Connecting, _route, $"Percobaan {attempt}/{total}");
                        }
                    });
                },
                linkedCts.Token);

            if (ok)
            {
                SetBackendStatus(BackendState.Connected, _route, "Terhubung");
                SetStatus("Backend siap.");
                return true;
            }

            SetBackendStatus(BackendState.Disconnected, _route, "Terputus");
            SetStatus("Backend tidak merespons.");
            return false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            SetBackendStatus(BackendState.Disconnected, _route, "Dibatalkan");
            throw;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception ex)
        {
            SetBackendStatus(BackendState.Disconnected, _route, "Error");
            SetStatus(ex.Message);
            return false;
        }
        finally
        {
            if (ReferenceEquals(_pingCts, linkedCts))
            {
                _pingCts = null;
            }
        }
    }
}