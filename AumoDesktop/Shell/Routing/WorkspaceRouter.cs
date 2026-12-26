using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private bool TryApplyWorkspaceRoute(AppRoute route, Frame frame, string caller)
    {
        RouteDefinition def = WorkspaceRoutes.Get(route);

        if (route == AppRoute.Home)
        {
            if (frame.Content is MainPage)
            {
                Log.Debug("[{Context}] ShowHome dilewati: MainPage sudah aktif.", LogContext);
                return true;
            }

            bool navigated = frame.Navigate(typeof(MainPage));
            if (!navigated && def.ResolvePage is not null)
            {
                Page homePage = def.ResolvePage();
                SetAppWorkspacePage(frame, homePage, reuseExisting: def.ReuseInstance);
                navigated = frame.Content is MainPage;
            }

            Log.Information(
                "[{Context}] ShowHome ke MainPage (navigated={Navigated}, content={ContentType}, isLoaded={IsLoaded}).",
                LogContext,
                navigated,
                frame.Content?.GetType().Name ?? "null",
                frame.IsLoaded);

            return navigated;
        }

        if (def.ResolvePage is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: ResolvePage null untuk {Route}.", LogContext, caller, route);
            return false;
        }

        Page? page = def.ReuseInstance && frame.Content is Page currentPage
            ? currentPage
            : def.ResolvePage();

        if (page is null)
        {
            Log.Warning("[{Context}] {Caller} gagal: ResolvePage mengembalikan null untuk {Route}.", LogContext, caller, route);
            return false;
        }

        SetAppWorkspacePage(frame, page, reuseExisting: def.ReuseInstance);

        Log.Information(
            "[{Context}] {Caller} -> {Route} (content={ContentType}, reused={Reuse}).",
            LogContext,
            caller,
            route,
            frame.Content?.GetType().Name ?? "null",
            def.ReuseInstance);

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