using System;
using AumoDesktop.Features.Home.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private bool TryApplyWorkspaceRoute(AppRoute route, Frame frame, string caller)
    {
        RouteDefinition def = WorkspaceRoutes.Get(route);

        if (route == AppRoute.Home)
        {
            if (frame.Content is HomePage)
            {
                LogHomeAlreadyActive(LogContext);
                return true;
            }

            bool navigated = false;

            try
            {
                navigated = frame.Navigate(typeof(HomePage));
            }
            catch (Exception ex)
            {
                LogNavigationFailed(LogContext, caller, route, ex);
            }

            if (!navigated && def.ResolvePage is not null)
            {
                try
                {
                    Page homePage = def.ResolvePage();
                    SetAppWorkspacePage(frame, homePage, reuseExisting: def.ReuseInstance);
                    navigated = frame.Content is HomePage;
                }
                catch (Exception ex)
                {
                    LogNavigationFailed(LogContext, caller, route, ex);
                }
            }

            LogHomeNavigated(LogContext, navigated, frame);
            return navigated;
        }

        if (def.ResolvePage is null)
        {
            LogResolvePageNull(LogContext, caller, route);
            return false;
        }

        Page? page;

        try
        {
            page = def.ReuseInstance && frame.Content is Page currentPage
                ? currentPage
                : def.ResolvePage();
        }
        catch (Exception ex)
        {
            LogNavigationFailed(LogContext, caller, route, ex);
            return false;
        }
        if (page is null)
        {
            LogPageReturnedNull(LogContext, caller, route);
            return false;
        }
        try
        {
            SetAppWorkspacePage(frame, page, reuseExisting: def.ReuseInstance);
        }
        catch (Exception ex)
        {
            LogNavigationFailed(LogContext, caller, route, ex);
            return false;
        }
        LogRouteApplied(LogContext, caller, route, frame, def.ReuseInstance);
        return true;
    }

    private static void SetAppWorkspacePage(Frame frame, Page page, bool reuseExisting)
    {
        if (reuseExisting && frame.Content is Page currentPage && currentPage.GetType() == page.GetType())
        {
            return;
        }

        frame.Content = page;
    }
}