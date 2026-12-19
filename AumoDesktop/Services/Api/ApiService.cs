using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;

namespace AumoDesktop.Services.Api;

public partial class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ApiExecutor _executor;

    public ApiService(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            TypeInfoResolver = AppJsonContext.Default
        };

        _executor = new ApiExecutor(new ApiResponseParser(_jsonOptions));
    }

    public static string MapStatusMessage(int statusCode, string? responseBody = null, string? fallbackMessage = null)
        => ApiStatusMessageMapper.Map(statusCode, responseBody, fallbackMessage);

    public void SetAuthToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            TokenStore.Instance.Clear();
        }
        else
        {
            TokenStore.Instance.Set(token);
        }
    }

    public async Task<bool> CheckServerHealthAsync(string healthEndpoint = "health", CancellationToken ct = default)
    {
        var normalized = ApiEndpointHelper.Normalize(healthEndpoint);
        try
        {
            using var response = await _httpClient.GetAsync(normalized, ct);
            if (!response.IsSuccessStatusCode)
            {
                var code = (int)response.StatusCode;
                AppLogger.Warn("ApiService", $"Health check GET {normalized} gagal: HTTP {code} ({MapStatusMessage(code)})");
            }
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            AppLogger.Warn("ApiService", $"Health check GET {normalized} exception ({MapStatusMessage(0)}): {ex.Message}");
            return false;
        }
    }

    private static JsonTypeInfo<TRequest> ResolveJsonTypeInfo<TRequest>()
    {
        return AppJsonContext.Default.GetTypeInfo(typeof(TRequest)) as JsonTypeInfo<TRequest>
            ?? throw new InvalidOperationException($"No JSON metadata is registered for {typeof(TRequest).FullName}.");
    }
}