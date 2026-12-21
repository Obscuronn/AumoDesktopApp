using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.ViewModels;
using AumoDesktop.Features.Periods.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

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
        if (RootFrame is { } rootFrame && rootFrame.Content is not MainPage)
        {
            rootFrame.Content = new MainPage();
        }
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