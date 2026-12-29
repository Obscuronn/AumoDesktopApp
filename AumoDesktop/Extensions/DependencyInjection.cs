using System;
using System.Net.Http;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.Extensions.DependencyInjection;

namespace AumoDesktop.Extensions;

public static partial class DependencyInjection
{
    public static IServiceCollection AddAumoServices(this IServiceCollection services)
    {
        services.AddHttpAndAuthServices();
        services.AddLedgerFeatureServices();
        services.AddReportFeatureServices();

        return services;
    }

    private static void AddHttpAndAuthServices(this IServiceCollection services)
    {
        services.AddSingleton<ITokenStore>(_ => TokenStore.Instance);
        services.AddTransient<AuthHeaderHandler>();

        services.AddHttpClient("AumoApi", client =>
        {
            client.BaseAddress = new Uri(ApiConfig.BaseUrl);
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                $"AumoDesktop/{GitHubUpdateService.GetCurrentVersionString()}");
            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "X-Client-Platform", "Windows-Desktop");
            client.Timeout = TimeSpan.FromSeconds(45);
        })
        .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            UseCookies = false,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        })
        .AddHttpMessageHandler<AuthHeaderHandler>();

        services.AddSingleton<ApiService>(sp =>
            new ApiService(sp.GetRequiredService<IHttpClientFactory>().CreateClient("AumoApi")));
        services.AddSingleton<IApiService>(sp => sp.GetRequiredService<ApiService>());

        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IGoogleAuthProvider, DesktopGoogleAuthProvider>();
    }
}