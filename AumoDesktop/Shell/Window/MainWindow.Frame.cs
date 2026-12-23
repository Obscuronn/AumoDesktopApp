using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.ViewModels;
using AumoDesktop.Features.Periods.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    // Hindari getter rekursif; gunakan ResolveWorkspaceFrame() sebagai satu sumber kebenaran
    private Frame? WorkspaceFrame => MainNavigation?.Content as Frame;

    private void ShowHome()
    {
        if (!TryGetWorkspaceFrame(nameof(ShowHome), out var frame))
        {
            return;
        }

        if (frame.Content is MainPage)
        {
            Log.Debug("[{Context}] ShowHome dilewati: MainPage sudah aktif.", LogContext);
            return;
        }

        bool navigated = NavigateWorkspace(typeof(MainPage));
        Log.Information(
            "[{Context}] ShowHome ke MainPage (navigated={Navigated}, content={ContentType}).",
            LogContext,
            navigated,
            frame.Content?.GetType().Name ?? "null");
    }

    private void ShowPeriods()
    {
        if (!TryGetWorkspaceFrame(nameof(ShowPeriods), out var frame))
        {
            return;
        }

        _periodsPage ??= new PeriodsPage(
            App.Current.Services.GetRequiredService<PeriodsPageViewModel>());

        SetWorkspacePage(frame, _periodsPage, reuseExisting: true);
    }

    private void ShowCoa()
    {
        if (!TryGetWorkspaceFrame(nameof(ShowCoa), out var frame))
        {
            return;
        }

        // Instans baru tiap tab dibuka agar data dimuat ulang dan tidak bocor antar akun
        var page = App.Current.Services.GetRequiredService<ChartOfAccountsPage>();
        SetWorkspacePage(frame, page, reuseExisting: false);
    }
}