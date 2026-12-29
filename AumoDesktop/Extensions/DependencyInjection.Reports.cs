using AumoDesktop.Features.Reports.FinancialStatements.Services;
using AumoDesktop.Features.Reports.FinancialStatements.ViewModels;
using AumoDesktop.Features.Reports.FinancialStatements.Views;
using AumoDesktop.Features.Reports.GeneralLedgers;
using AumoDesktop.Features.Reports.TrialBalances.Services;
using AumoDesktop.Features.Reports.TrialBalances.ViewModels;
using AumoDesktop.Features.Reports.TrialBalances.Views;
using AumoDesktop.Features.Reports.Worksheet;
using Microsoft.Extensions.DependencyInjection;

namespace AumoDesktop.Extensions;

public static partial class DependencyInjection
{
    private static void AddReportFeatureServices(this IServiceCollection services)
    {
        services.AddSingleton<IGeneralLedgersService, GeneralLedgersService>();
        services.AddSingleton<ITrialBalancesApiService, TrialBalancesApiService>();
        services.AddSingleton<IWorksheetService, WorksheetService>();

        services.AddTransient<WorksheetPageViewModel>();
        services.AddTransient<WorksheetPage>();

        services.AddTransient<UnadjustedTrialBalanceViewModel>();
        services.AddTransient<AdjustedTrialBalanceViewModel>();
        services.AddTransient<PostClosingTrialBalanceViewModel>();
        services.AddTransient<UnadjustedTrialBalancePage>();
        services.AddTransient<AdjustedTrialBalancePage>();
        services.AddTransient<PostClosingTrialBalancePage>();

        services.AddSingleton<IFinancialStatementsApiService, FinancialStatementsApiService>();
        services.AddTransient<IncomeStatementViewModel>();
        services.AddTransient<RetainedEarningsViewModel>();
        services.AddTransient<StatementOfCashFlowViewModel>();
        services.AddTransient<StatementOfFinancialPositionViewModel>();
        services.AddTransient<IncomeStatementPage>();
        services.AddTransient<RetainedEarningsPage>();
        services.AddTransient<StatementOfCashFlowPage>();
        services.AddTransient<StatementOfFinancialPositionPage>();
    }
}