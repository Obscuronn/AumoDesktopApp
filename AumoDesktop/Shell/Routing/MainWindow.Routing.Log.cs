using System;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private static void LogHomeAlreadyActive(string context)
        => Log.Debug("[{Context}] ShowHome dilewati: MainPage sudah aktif.", context);

    private static void LogHomeNavigated(string context, bool navigated, Frame frame)
        => Log.Information(
            "[{Context}] ShowHome ke MainPage (navigated={Navigated}, content={ContentType}, isLoaded={IsLoaded}).",
            context,
            navigated,
            frame.Content?.GetType().Name ?? "null",
            frame.IsLoaded);

    private static void LogNavigationFailed(string context, string caller, object route, Exception ex)
        => Log.Error(
            ex,
            "[{Context}] {Caller} gagal navigasi Frame untuk {Route}.",
            context,
            caller,
            route);

    private static void LogResolvePageNull(string context, string caller, object route)
        => Log.Warning("[{Context}] {Caller} gagal: ResolvePage null untuk {Route}.", context, caller, route);

    private static void LogPageReturnedNull(string context, string caller, object route)
        => Log.Warning("[{Context}] {Caller} gagal: ResolvePage mengembalikan null untuk {Route}.", context, caller, route);

    private static void LogRouteApplied(string context, string caller, object route, Frame frame, bool reused)
        => Log.Information(
            "[{Context}] {Caller} -> {Route} (content={ContentType}, reused={Reuse}).",
            context,
            caller,
            route,
            frame.Content?.GetType().Name ?? "null",
            reused);
}