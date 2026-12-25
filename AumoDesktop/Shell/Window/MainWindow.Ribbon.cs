using System;
using System.Threading.Tasks;
using AumoDesktop;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Ribbon;
using AumoDesktop.Shell.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private async Task ShowReportPageAsync<TPage>(string statusTitle, Func<TPage, Task> loadAction)
        where TPage : Page
    {
        if (!TryGetWorkspaceFrame(nameof(ShowReportPageAsync), out Frame frame))
        {
            return;
        }

        var page = App.Current.Services.GetRequiredService<TPage>();
        SetWorkspacePage(frame, page, reuseExisting: false);
        SetStatus($"● Membuka {statusTitle}...");
        await loadAction(page);
        SetStatus($"● {statusTitle} dimuat.");
    }

    internal void OnRibbonTabChanged(object? sender, RibbonTabChangedEventArgs e)
    {
        var version = GitHubUpdateService.GetCurrentVersionString();
        SetStatus($"● Tab aktif: {e.Text} | Versi: v{version} | Server: {ApiConfig.BaseUrl}");

        NavigateByTag(e.Tag, nameof(OnRibbonTabChanged));
    }

    private void OnNavigationRequested(object? sender, string tag)
    {
        NavigateByTag(tag, nameof(OnNavigationRequested));
    }

    private void NavigateByTag(string? tag, string caller)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            return;
        }

        if (!TryGetWorkspaceFrame(caller, out Frame frame))
        {
            return;
        }

        if (!WorkspaceRoutes.TryParseTag(tag, out AppRoute route))
        {
            Log.Warning("[{Context}] {Caller} mengabaikan tag tidak dikenal: {Tag}.", LogContext, caller, tag);
            return;
        }

        if (!TryApplyWorkspaceRoute(route, frame, caller))
        {
            Log.Warning("[{Context}] {Caller} gagal menerapkan rute {Route} (tag={Tag}).", LogContext, caller, route, tag);
        }
    }

    private bool TryApplyWorkspaceRoute(AppRoute route, Frame frame, string caller)
    {
        var routeType = route.GetType();
        var pageType = routeType.GetProperty("PageType")?.GetValue(route) as Type
            ?? routeType.GetField("PageType")?.GetValue(route) as Type;

        if (pageType is null || !typeof(Page).IsAssignableFrom(pageType))
        {
            Log.Warning("[{Context}] {Caller} tidak dapat menentukan tipe halaman untuk rute {Route}.", LogContext, caller, route);
            return false;
        }

        if (App.Current.Services.GetRequiredService(pageType) is not Page page)
        {
            return false;
        }

        SetWorkspacePage(frame, page, reuseExisting: false);
        return true;
    }
}