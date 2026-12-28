using System;
using System.Threading.Tasks;
using AumoDesktop;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Update;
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

        if (!string.IsNullOrEmpty(e.Tag))
        {
            NavigateByTag(e.Tag, nameof(OnRibbonTabChanged));
        }
    }

    private void OnNavigationRequested(object? sender, string tag)
    {
        NavigateByTag(tag, nameof(OnNavigationRequested));
    }

}