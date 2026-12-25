using AumoDesktop.Shell.Navigation;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private void ShowHome() => NavigateTo(AppRoute.Home, nameof(ShowHome));

    private void ShowPeriods() => NavigateTo(AppRoute.Periods, nameof(ShowPeriods));

    private void ShowCoa() => NavigateTo(AppRoute.ChartOfAccounts, nameof(ShowCoa));
}