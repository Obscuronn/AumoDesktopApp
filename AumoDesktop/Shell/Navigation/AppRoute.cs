using System;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.ViewModels;
using AumoDesktop.Features.Periods.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Navigation;

public enum AppRoute
{
    Home,
    Periods,
    ChartOfAccounts
}

public sealed record RouteDefinition(
    AppRoute Route,
    string Tag,
    bool UseFrameNavigate,
    Type? PageType,
    Func<Page>? ResolvePage,
    bool ReuseInstance);

public static class WorkspaceRoutes
{
    public static RouteDefinition Get(AppRoute route) => route switch
    {
        AppRoute.Home => new(
            AppRoute.Home,
            Tag: "home",
            UseFrameNavigate: true,
            PageType: typeof(MainPage),
            ResolvePage: null,
            ReuseInstance: true),

        AppRoute.Periods => new(
            AppRoute.Periods,
            Tag: "periods",
            UseFrameNavigate: false,
            PageType: typeof(PeriodsPage),
            ResolvePage: static () => new PeriodsPage(
                App.Current.Services.GetRequiredService<PeriodsPageViewModel>()),
            ReuseInstance: true),

        AppRoute.ChartOfAccounts => new(
            AppRoute.ChartOfAccounts,
            Tag: "coa",
            UseFrameNavigate: false,
            PageType: typeof(ChartOfAccountsPage),
            ResolvePage: static () => App.Current.Services.GetRequiredService<ChartOfAccountsPage>(),
            ReuseInstance: false),

        _ => throw new ArgumentOutOfRangeException(nameof(route), route, null)
    };

    public static bool TryParseTag(string? tag, out AppRoute route)
    {
        switch (tag?.Trim().ToLowerInvariant())
        {
            case "home":
                route = AppRoute.Home;
                return true;
            case "periods":
                route = AppRoute.Periods;
                return true;
            case "coa" or "chart-of-accounts" or "chartofaccounts":
                route = AppRoute.ChartOfAccounts;
                return true;
            default:
                route = default;
                return false;
        }
    }
}