using AumoDesktop;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;

namespace AumoDesktop.Shell.Routing;

public sealed partial class MainWindow : Window
{
    private const string LogContext = nameof(MainWindow);
    private AppRoute? _currentRoute;

    private void ShowHome() => NavigateTo(AppRoute.Home, nameof(ShowHome));

    private void ShowPeriods() => NavigateTo(AppRoute.Periods, nameof(ShowPeriods));

    private void ShowCoa() => NavigateTo(AppRoute.ChartOfAccounts, nameof(ShowCoa));

    internal void WireWorkspaceNavigation()
    {
    }

    internal void DetachWorkspaceNavigation()
    {
    }

    private bool TryGetWorkspaceFrame(string caller, out Frame frame)
    {
        if (Content is DependencyObject content && TryFindWorkspaceFrame(content, out frame))
        {
            return true;
        }

        Log.Warning("[{Context}] {Caller} tidak menemukan frame workspace.", LogContext, caller);
        frame = null!;
        return false;
    }

    private static bool TryFindWorkspaceFrame(DependencyObject root, out Frame frame)
    {
        if (root is Frame workspaceFrame)
        {
            frame = workspaceFrame;
            return true;
        }

        int childCount = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < childCount; i++)
        {
            if (TryFindWorkspaceFrame(VisualTreeHelper.GetChild(root, i), out frame))
            {
                return true;
            }
        }

        frame = null!;
        return false;
    }

    public bool NavigateTo(AppRoute route, string? source = null)
    {
        WireWorkspaceNavigation();

        string caller = source ?? route.ToString();
        if (!TryGetWorkspaceFrame(caller, out Frame frame))
        {
            return false;
        }

        if (!TryApplyWorkspaceRoute(route, frame, caller))
        {
            return false;
        }

        _currentRoute = route;
        SyncNavigationSelection(route);
        return true;
    }

    public bool NavigateByTag(string tag, string source)
    {
        if (!TryGetWorkspaceFrame(source, out Frame frame))
        {
            return false;
        }

        if (!WorkspaceRoutes.TryParseTag(tag, out AppRoute route))
        {
            Log.Warning("[Routing] Tag tidak dikenali: {Tag} (source={Source})", tag, source);
            return false;
        }

        // Sesuaikan dengan nama properti/method resmi di WorkspaceRoutes / RouteDefinition kamu:
        // contoh: RouteDefinition def = WorkspaceRoutes.Get(route);
        if (TryApplyWorkspaceRoute(route, frame, source))
        {
            _currentRoute = route;
            SyncNavigationSelection(route);
            return true;
        }

        Log.Warning("[Routing] Gagal menerapkan rute untuk tag {tag} (route={route})", tag, route);
        return false;
    }

    private void SyncNavigationSelection(AppRoute route)
    {
    }
}