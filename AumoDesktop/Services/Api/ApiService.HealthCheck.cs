using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;

namespace AumoDesktop.Services.Api;

public partial class ApiService
{
    public Task<bool> CheckServerHealthAsync(string healthEndpoint = "health", CancellationToken ct = default)
        => CheckServerHealthCoreAsync(healthEndpoint, maxAttempts: 1, onAttempt: null, ct);

    public Task<bool> WaitForServerReadyAsync(
        string healthEndpoint = "health",
        int maxAttempts = 6,
        Action<int, int, string>? onAttempt = null,
        CancellationToken ct = default)
        => CheckServerHealthCoreAsync(healthEndpoint, Math.Max(1, maxAttempts), onAttempt, ct);

    internal async Task<bool> CheckServerHealthCoreAsync(
        string healthEndpoint,
        int maxAttempts,
        Action<int, int, string>? onAttempt,
        CancellationToken ct)
    {
        var normalized = ApiEndpointHelper.Normalize(healthEndpoint);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            var statusNote = attempt == 1
                ? "Memeriksa server..."
                : $"Membangunkan server ({attempt}/{maxAttempts})...";
            onAttempt?.Invoke(attempt, maxAttempts, statusNote);

            try
            {
                using var response = await _httpClient.GetAsync(normalized, ct);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                var code = (int)response.StatusCode;
                AppLogger.Warn(
                    "ApiService",
                    $"Health check GET {normalized} gagal (percobaan {attempt}/{maxAttempts}): HTTP {code} ({MapStatusMessage(code)})");

                if (!IsTransientStatusCode(code) || attempt == maxAttempts)
                {
                    return false;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppLogger.Warn(
                    "ApiService",
                    $"Health check GET {normalized} exception (percobaan {attempt}/{maxAttempts}): {ex.Message}");

                if (attempt == maxAttempts)
                {
                    return false;
                }
            }

            var delaySeconds = Math.Min(120, attempt * 4);
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds), ct);
        }

        return false;
    }

    private static bool IsTransientStatusCode(int statusCode)
        => statusCode is 408 or 429 or 502 or 503 or 504;
}