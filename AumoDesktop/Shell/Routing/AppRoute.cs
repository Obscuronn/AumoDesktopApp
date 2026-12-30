using System;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Home.Views;
using AumoDesktop.Features.JournalEntry.Views;
using AumoDesktop.Features.Periods.ViewModels;
using AumoDesktop.Features.Periods.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Routing;

public enum AppRoute
{
    Home,
    Periods,
    ChartOfAccounts,
    JournalEntry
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
            PageType: typeof(HomePage),
            ResolvePage: null,
            ReuseInstance: true),

        AppRoute.Periods => new(
            AppRoute.Periods,
            Tag: "periods",
            UseFrameNavigate: false,
            PageType: typeof(PeriodsPage),
            ResolvePage: static () => new PeriodsPage(
                App.Current.Services.GetRequiredService<PeriodsPageViewModel>()),
            ReuseInstance: false),

        AppRoute.ChartOfAccounts => new(
            AppRoute.ChartOfAccounts,
            Tag: "coa",
            UseFrameNavigate: false,
            PageType: typeof(ChartOfAccountsPage),
            ResolvePage: static () => App.Current.Services.GetRequiredService<ChartOfAccountsPage>(),
            ReuseInstance: false),

        AppRoute.JournalEntry => new(
            AppRoute.JournalEntry,
            Tag: "journal-entry",
            UseFrameNavigate: false,
            PageType: typeof(JournalEntryPage),
            ResolvePage: static () => App.Current.Services.GetRequiredService<JournalEntryPage>(),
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
            case "journal" or "journal-entry" or "journalentry":
                route = AppRoute.JournalEntry;
                return true;
            default:
                route = default;
                return false;
        }
    }
}