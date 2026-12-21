using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Services;

namespace AumoDesktop.Services.Api;

internal static class ApiExecutionHelper
{
    public static Task HandleTransientStatusAsync(
        string method,
        string path,
        HttpStatusCode statusCode,
        int attempt,
        int maxAttempts,
        bool skipGate,
        Action? onTransientFailure,
        CancellationToken ct)
    {
        NotifyFailureIfNeeded(skipGate, onTransientFailure);

        AppLogger.Warn(
            "ApiService",
            $"Transient HTTP {(int)statusCode} pada {method} {path} (percobaan {attempt}/{maxAttempts}), mencoba ulang...");

        return Task.Delay(ApiRetryPolicy.GetDelay(attempt), ct);
    }

    public static Task HandleTransientExceptionAsync(
        string method,
        string path,
        Exception ex,
        int attempt,
        int maxAttempts,
        bool skipGate,
        Action? onTransientFailure,
        CancellationToken ct)
    {
        NotifyFailureIfNeeded(skipGate, onTransientFailure);

        AppLogger.Warn(
            "ApiService",
            $"Transient error pada {method} {path} (percobaan {attempt}/{maxAttempts}): {ex.Message}");

        return Task.Delay(ApiRetryPolicy.GetDelay(attempt), ct);
    }

    public static ApiResponse<T> CreateExhaustedResponse<T>(string method, string path)
    {
        const string exhaustedMsg = "Gagal memproses permintaan setelah beberapa kali percobaan.";
        AppLogger.Error("ApiService", $"{method} {path}: {exhaustedMsg}");

        return new ApiResponse<T>
        {
            IsSuccess = false,
            StatusCode = 0,
            ErrorMessage = exhaustedMsg
        };
    }

    public static bool IsHealthEndpoint(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        var trimmed = path.Trim().TrimStart('/');
        return trimmed.Equals("health", StringComparison.OrdinalIgnoreCase)
            || trimmed.StartsWith("health?", StringComparison.OrdinalIgnoreCase)
            || trimmed.EndsWith("/health", StringComparison.OrdinalIgnoreCase)
            || trimmed.Contains("/health?", StringComparison.OrdinalIgnoreCase);
    }

    private static void NotifyFailureIfNeeded(bool skipGate, Action? onTransientFailure)
    {
        if (!skipGate)
        {
            onTransientFailure?.Invoke();
        }
    }
}