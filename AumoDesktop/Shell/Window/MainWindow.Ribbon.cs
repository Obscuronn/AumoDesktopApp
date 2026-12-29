using System;
using System.Threading.Tasks;
using AumoDesktop;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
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

    private async void OnRibbonCommand(object? sender, object command)
    {
        var commandKey = command as string ?? command?.ToString();
        if (string.IsNullOrWhiteSpace(commandKey))
        {
            return;
        }

        switch (commandKey)
        {
            case RibbonCommand.New:
                await ((dynamic)this).NewAsync();
                break;
            case RibbonCommand.Save:
                await SaveAsync();
                break;
            case RibbonCommand.Ping:
                await PingAsync();
                break;
            case RibbonCommand.CheckUpdate:
                if (_updates is not null)
                {
                    await _updates.CheckAndPromptAsync(Content?.XamlRoot, isManualCheck: true);
                }
                break;
            case RibbonCommand.RefreshPeriods:
                NavigateTo(AppRoute.Periods, source: "Ribbon.RefreshPeriods");
                await RefreshPeriodsAsync();
                break;
            case RibbonCommand.RefreshCoa:
            case RibbonCommand.ImportCoa:
            case RibbonCommand.AddCoa:
            case RibbonCommand.EditCoa:
            case RibbonCommand.DeleteCoa:
                await HandleCoaRibbonCommandAsync(commandKey);
                break;
            case RibbonCommand.Logout:
                await LogoutAsync();
                break;
            case RibbonCommand.ComingSoon:
                SetStatus("● Fitur ini belum tersedia.");
                break;
        }
    }

    private object? GetActiveWorkspacePage() =>
        TryGetWorkspaceFrame(nameof(GetActiveWorkspacePage), out Frame frame)
            ? frame.Content
            : null;
}