using System;
using System.Threading;
using System.Threading.Tasks;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.Dialogs;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Shell.Status;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Ribbon;

public sealed partial class RibbonHomePanel : UserControl
{
    public event EventHandler<string>? CommandInvoked;

    public RibbonHomePanel()
    {
        InitializeComponent();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is RibbonButton { CommandId: { Length: > 0 } commandId })
        {
            CommandInvoked?.Invoke(this, commandId);
        }
    }

    private async Task PingAsync()
    {
        SetStatus("● Menghubungi backend...");

        switch (GetActiveWorkspacePage())
        {
            case PeriodsPage periodsPage:
                await periodsPage.ViewModel.FetchPeriodsCommand.ExecuteAsync(null);
                break;
            case ChartOfAccountsPage coaPage:
                await coaPage.RefreshAsync();
                break;
        }

        SetStatus($"● Terhubung | Versi: v{GitHubUpdateService.GetCurrentVersionString()}");
    }

    private Page? GetActiveWorkspacePage()
    {
        throw new NotImplementedException();
    }

    private void SetStatus(string v)
    {
        throw new NotImplementedException();
    }

    private async Task<bool> TryHandlePingRibbonCommandAsync(string commandKey)
    {
        if (commandKey != RibbonCommand.Ping)
        {
            return false;
        }

        Log.Information("Ribbon command routed to ping handler: {CommandKey}", commandKey);
        await PingAsync();
        return true;
    }
}