using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AumoDesktop.Services.Api;

public partial class ApiService
{
    public Task<ApiResponse<T>> GetAsync<T>(string endpoint, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<T>("GET", path, () => _httpClient.GetAsync(path, ct), isIdempotent: true, ct);
    }

    public Task<ApiResponse<TResponse>> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<TResponse>("POST", path, () => _httpClient.PostAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<bool>> PostAsync<TRequest>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<bool>("POST", path, () => _httpClient.PostAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<TResponse>> PostEmptyAsync<TResponse>(string endpoint, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<TResponse>("POST", path, () => _httpClient.PostAsync(path, content: null, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<bool>> PostEmptyAsync(string endpoint, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<bool>("POST", path, () => _httpClient.PostAsync(path, content: null, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<TResponse>> PostMultipartAsync<TResponse>(string endpoint, MultipartFormDataContent content, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<TResponse>("POST", path, () => _httpClient.PostAsync(path, content, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<TResponse>> PutAsync<TRequest, TResponse>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<TResponse>("PUT", path, () => _httpClient.PutAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: true, ct);
    }

    public Task<ApiResponse<bool>> PutAsync<TRequest>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<bool>("PUT", path, () => _httpClient.PutAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: true, ct);
    }

    public Task<ApiResponse<TResponse>> PatchAsync<TRequest, TResponse>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<TResponse>("PATCH", path, () => _httpClient.PatchAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<bool>> PatchAsync<TRequest>(string endpoint, TRequest payload, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        var typeInfo = ResolveJsonTypeInfo<TRequest>();
        return _executor.SendAsync<bool>("PATCH", path, () => _httpClient.PatchAsJsonAsync(path, payload, typeInfo, ct), isIdempotent: false, ct);
    }

    public Task<ApiResponse<bool>> DeleteAsync(string endpoint, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<bool>("DELETE", path, () => _httpClient.DeleteAsync(path, ct), isIdempotent: true, ct);
    }

    public Task<ApiResponse<TResponse>> DeleteAsync<TResponse>(string endpoint, CancellationToken ct = default)
    {
        var path = ApiEndpointHelper.Normalize(endpoint);
        return _executor.SendAsync<TResponse>("DELETE", path, () => _httpClient.DeleteAsync(path, ct), isIdempotent: true, ct);
    }
}