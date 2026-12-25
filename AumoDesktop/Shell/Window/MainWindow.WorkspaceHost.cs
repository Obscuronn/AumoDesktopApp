using System;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Shell.Navigation;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private AppRoute? _currentRoute;
    private bool _isSyncingNavigationUi;
    private bool _isWorkspaceNavigationWired;

    private void WireWorkspaceNavigation()
    {
        if (_isWorkspaceNavigationWired || MainNavigation is null)
        {
            return;
        }

        MainNavigation.NavigationRequested += OnNavigationRequested;
        _isWorkspaceNavigationWired = true;
    }

    private void DetachWorkspaceNavigation()
    {
        if (!_isWorkspaceNavigationWired || MainNavigation is null)
        {
            return;
        }

        MainNavigation.NavigationRequested -= OnNavigationRequested;
        _isWorkspaceNavigationWired = false;
    }

    private Frame? ResolveWorkspaceFrame()
    {
        if (MainNavigation is null)
        {
            return null;
        }

        if (MainNavigation.CurrentFrame is { } currentFrame)
        {
            return currentFrame;
        }

        return MainNavigation.FindName("ContentFrame") as Frame;
    }

    private bool TryGetWorkspaceFrame(string caller, out Frame frame)
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: MainNavigation null.", LogContext, caller);
            frame = null!;
            return false;
        }

        if (ResolveWorkspaceFrame() is not { } resolved)
        {
            Log.Warning("[{Context}] {Caller} gagal: ContentFrame di MainNavigation tidak ditemukan.", LogContext, caller);
            frame = null!;
            return false;
        }

        frame = resolved;
        return true;
    }

    private static void SetWorkspacePage(Frame frame, Page page, bool reuseExisting)
    {
        if (reuseExisting && ReferenceEquals(frame.Content, page))
        {
            return;
        }

        frame.Content = page;
    }

    public bool NavigateTo(AppRoute route, string? source = null)
    {
        WireWorkspaceNavigation();

        string caller = source ?? route.ToString();
        if (!TryGetWorkspaceFrame(caller, out Frame frame))
        {
            return false;
        }

        RouteDefinition def = WorkspaceRoutes.Get(route);

        if (route == AppRoute.Home)
        {
            if (frame.Content is MainPage)
            {
                _currentRoute = AppRoute.Home;
                SyncNavigationSelection(route);
                Log.Debug("[{Context}] ShowHome dilewati: MainPage sudah aktif.", LogContext);
                return true;
            }

            bool navigated = NavigateWorkspace(typeof(MainPage));
            Log.Information(
                "[{Context}] ShowHome ke MainPage (navigated={Navigated}, content={ContentType}).",
                LogContext,
                navigated,
                frame.Content?.GetType().Name ?? "null");

            if (!navigated)
            {
                return false;
            }

            _currentRoute = AppRoute.Home;
            SyncNavigationSelection(route);
            return true;
        }

        if (def.ResolvePage is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: ResolvePage null untuk {Route}.", LogContext, caller, route);
            return false;
        }

        Page page = route switch
        {
            AppRoute.Periods => _periodsPage ??= (PeriodsPage)def.ResolvePage(),
            _ => def.ResolvePage()
        };

        SetWorkspacePage(frame, page, reuseExisting: def.ReuseInstance);
        _currentRoute = route;
        SyncNavigationSelection(route);

        Log.Information(
            "[{Context}] {Caller} -> {Route} (content={ContentType}, reused={Reuse}).",
            LogContext,
            caller,
            route,
            frame.Content?.GetType().Name ?? "null",
            def.ReuseInstance);

        return true;
    }

    public bool NavigateByTag(string? tag, string? source = null)
    {
        if (!WorkspaceRoutes.TryParseTag(tag, out AppRoute route))
        {
            Log.Warning(
                "[{Context}] {Caller} mengabaikan tag navigasi tidak dikenal: '{Tag}'.",
                LogContext,
                source ?? nameof(NavigateByTag),
                tag ?? "<null>");
            return false;
        }

        return NavigateTo(route, source);
    }

    private void SyncNavigationSelection(AppRoute route)
    {
        if (_isSyncingNavigationUi || MainNavigation is null)
        {
            return;
        }

        _isSyncingNavigationUi = true;
        try
        {
            string tag = WorkspaceRoutes.Get(route).Tag;
            // Panggil method seleksi item di MainNavigation bila sudah ada, misal SelectItemByTag(tag)
            _ = tag;
        }
        finally
        {
            _isSyncingNavigationUi = false;
        }
    }
}