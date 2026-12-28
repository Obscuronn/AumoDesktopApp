using System;
using Sentry;

namespace AumoDesktop;

public static class AppSentry
{
    private const string Dsn = "https://71dd47a1ddcc1a7b4c65e98f2dc049d5@o4512677232508928.ingest.us.sentry.io/4512677243584512";
    private static IDisposable? _sentryGuard;

    public static void Init()
    {
        if (_sentryGuard is not null)
        {
            return;
        }

        _sentryGuard = SentrySdk.Init(options =>
        {
            // Sebaiknya pindahkan ke environment variable (SENTRY_DSN) / konfigurasi sebelum repo dipublikasikan
            options.Dsn = Dsn;
            options.AutoSessionTracking = true;
            options.IsGlobalModeEnabled = true;

#if DEBUG
            options.Environment = "development";
            options.Debug = true;
#else
            options.Environment = "production";
            options.Debug = false;
#endif
        });
    }

    public static void CaptureMessage(string message, SentryLevel level = SentryLevel.Info)
        => SentrySdk.CaptureMessage(message, level);

    public static void CaptureException(Exception exception)
        => SentrySdk.CaptureException(exception);

    public static void LogInfo(string message)
        => SentrySdk.Logger.LogInfo(message);

    public static void LogError(string template, params object[] args)
        => SentrySdk.Logger.LogError(template, args);

    public static void SetRoute(string route)
        => SentrySdk.ConfigureScope(scope => scope.SetTag("route", route));

    public static void Shutdown()
    {
        _sentryGuard?.Dispose();
        _sentryGuard = null;
    }
}