using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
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

    private static JsonTypeInfo<TRequest> ResolveJsonTypeInfo<TRequest>()
    {
        return AppJsonContext.Default.GetTypeInfo(typeof(TRequest)) as JsonTypeInfo<TRequest>
            ?? throw new InvalidOperationException($"No JSON metadata is registered for {typeof(TRequest).FullName}.");
    }
}