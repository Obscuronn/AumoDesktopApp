using AumoDesktop.Features.Auth.ViewModels;
using AumoDesktop.Features.ChartOfAccounts;
using AumoDesktop.Features.ChartOfAccounts.Services;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.JournalEntry.Models;
using AumoDesktop.Features.JournalEntry.Services;
using AumoDesktop.Features.JournalEntry.ViewModels;
using AumoDesktop.Features.JournalEntry.Views;
using AumoDesktop.Features.Periods.Services;
using AumoDesktop.Features.Periods.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AumoDesktop.Extensions;

public static partial class DependencyInjection
{
    private static void AddLedgerFeatureServices(this IServiceCollection services)
    {
        services.AddSingleton<IPeriodsService, PeriodsService>();
        services.AddTransient<PeriodsPageViewModel>();

        services.AddSingleton<IChartOfAccountsService, ChartOfAccountsService>();
        services.AddTransient<ChartOfAccountsViewModel>();
        services.AddTransient<ChartOfAccountsPage>();

        services.AddSingleton<IJournalEntryService, JournalEntryService>();
        services.AddTransient<JournalEntryFormViewModel>();
        services.AddTransient<JournalEntryPage>();

        services.AddTransient<GoogleSignInViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
    }
}