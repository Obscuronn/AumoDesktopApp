using System;
using System.Threading.Tasks;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Ribbon;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    public Frame? CurrentFrame => Content as Frame;
    private Frame? ActiveFrame => CurrentFrame;

    private async Task ShowReportPageAsync<TPage>(string statusTitle, Func<TPage, Task> loadAction)
        where TPage : Page
    {
        if (ActiveFrame is not { } frame)
        {
            return;
        }

        var page = App.Current.Services.GetRequiredService<TPage>();
        frame.Content = page;
        SetStatus($"● Membuka {statusTitle}...");
        await loadAction(page);
        SetStatus($"● {statusTitle} dimuat.");
    }

    internal void OnRibbonTabChanged(object? sender, RibbonTabChangedEventArgs e)
    {
        if (ActiveFrame is null)
        {
            return;
        }

        var version = GitHubUpdateService.GetCurrentVersionString();
        SetStatus($"● Tab aktif: {e.Text} | Versi: v{version} | Server: {ApiConfig.BaseUrl}");
        NavigateByTag(e.Tag);
    }

    private void OnNavigationRequested(object? sender, string tag)
    {
        if (ActiveFrame is null || string.IsNullOrWhiteSpace(tag))
        {
            return;
        }

        NavigateByTag(tag);
    }

    private void NavigateByTag(string? tag)
    {
        switch (tag)
        {
            case "periods":
                ShowPeriods();
                break;
            case "coa":
                ShowCoa();
                break;
            default:
                ShowHome();
                break;
        }
    }
}