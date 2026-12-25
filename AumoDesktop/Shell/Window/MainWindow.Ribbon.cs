using System;
using System.Threading.Tasks;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Ribbon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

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

        if (!string.IsNullOrWhiteSpace(e.Tag) && WorkspaceRoutes.TryParseTag(e.Tag, out _))
        {
            NavigateByTag(e.Tag, source: "RibbonTabChanged");
        }
    }

    private void OnNavigationRequested(object? sender, string tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
        {
            return;
        }

        NavigateByTag(tag, source: "NavigationRequested");
    }
}