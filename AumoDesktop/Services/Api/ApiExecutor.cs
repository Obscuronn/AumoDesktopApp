using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AumoDesktop.Services.Api;

internal sealed class ApiExecutor
{
    private readonly ApiResponseParser _parser;
    private readonly Func<CancellationToken, Task>? _beforeSendAsync;
    private readonly Action? _onTransientFailure;

    public ApiExecutor(
        ApiResponseParser parser,
        Func<CancellationToken, Task>? beforeSendAsync = null,
        Action? onTransientFailure = null)
    {
        ArgumentNullException.ThrowIfNull(parser);
        _parser = parser;
        _beforeSendAsync = beforeSendAsync;
        _onTransientFailure = onTransientFailure;
    }

    public async Task<ApiResponse<T>> SendAsync<T>(
        string method,
        string path,
        Func<Task<HttpResponseMessage>> httpCall,
        bool isIdempotent,
        CancellationToken ct)
    {
        int maxAttempts = ApiRetryPolicy.MaxAttempts(isIdempotent);
        bool skipGate = ApiExecutionHelper.IsHealthEndpoint(path);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                if (!skipGate && _beforeSendAsync is not null)
                {
                    await _beforeSendAsync(ct);
                }

                using var response = await httpCall();

                if (attempt < maxAttempts && ApiRetryPolicy.IsTransientStatus(response.StatusCode))
                {
                    await ApiExecutionHelper.HandleTransientStatusAsync(
                        method, path, response.StatusCode, attempt, maxAttempts, skipGate, _onTransientFailure, ct);
                    continue;
                }

                return await _parser.BuildAsync<T>(method, path, response, ct);
            }
            catch (Exception ex) when (attempt < maxAttempts && ApiRetryPolicy.IsTransientException(ex, ct))
            {
                await ApiExecutionHelper.HandleTransientExceptionAsync(
                    method, path, ex, attempt, maxAttempts, skipGate, _onTransientFailure, ct);
            }
            catch (Exception ex)
            {
                return ApiErrorMapper.FromException<T>(method, path, ex, ct);
            }
        }

        return ApiExecutionHelper.CreateExhaustedResponse<T>(method, path);
    }
}