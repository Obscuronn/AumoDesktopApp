using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.ViewModels;
using AumoDesktop.Features.Periods.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private Frame? RootFrame => FindFrame(Content);

    private static Frame? FindFrame(object? element)
    {
        if (element is Frame frame)
        {
            return frame;
        }

        if (element is not DependencyObject dependencyObject)
        {
            return null;
        }

        var childCount = VisualTreeHelper.GetChildrenCount(dependencyObject);
        for (var i = 0; i < childCount; i++)
        {
            var found = FindFrame(VisualTreeHelper.GetChild(dependencyObject, i));
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private void ShowHome()
    {
        if (MainNavigation is null)
        {
            Log.Warning("[{Context}] ShowHome gagal: MainNavigation null.", LogContext);
            return;
        }

        if (MainNavigation.Content is MainPage)
        {
            Log.Debug("[{Context}] ShowHome dilewati: MainPage sudah aktif.", LogContext);
            return;
        }

        // Jika RibbonNavigationView punya NavigateFrame(typeof(MainPage), ...), pakai jalur itu
        // agar konsisten dengan NavigateWorkspace.
        bool navigated = NavigateWorkspace(typeof(MainPage));
        Log.Information(
            "[{Context}] ShowHome navigasi ke MainPage (navigated={Navigated}, rootFrameContent={RootContentType}).",
            LogContext,
            navigated,
            RootFrame?.Content?.GetType().Name ?? "null");
    }

    private void ShowPeriods()
    {
        if (RootFrame is not { } rootFrame)
        {
            return;
        }

        _periodsPage ??= new PeriodsPage(
            App.Current.Services.GetRequiredService<PeriodsPageViewModel>());

        if (!ReferenceEquals(rootFrame.Content, _periodsPage))
        {
            rootFrame.Content = _periodsPage;
        }
    }

    private void ShowCoa()
    {
        if (RootFrame is not { } rootFrame)
        {
            return;
        }

        // Halaman dibuat baru setiap tab dibuka agar data selalu dimuat ulang (dan tidak tersisa antar akun)
        rootFrame.Content = App.Current.Services.GetRequiredService<ChartOfAccountsPage>();
    }
}