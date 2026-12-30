using System;
using System.Threading.Tasks;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.Dialogs;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Services.Github;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private async Task RefreshPeriodsAsync()
    {
        if (GetActiveWorkspacePage() is PeriodsPage periodsPage)
        {
            SetStatus("● Memuat ulang daftar periode...");
            await periodsPage.ViewModel.FetchPeriodsCommand.ExecuteAsync(null);
            SetStatus("● Daftar periode diperbarui.");
        }
    }

    private async Task NewPeriodAsync()
    {
        var xamlRoot = MainNavigation?.XamlRoot ?? Content?.XamlRoot;

        // Di halaman Periods, tombol "Baru" membuka dialog Buka Periode Baru
        if (GetActiveWorkspacePage() is PeriodsPage periodsPage && xamlRoot is not null)
        {
            SetStatus("● Membuka form periode baru...");

            var dialog = new OpenNewPeriodDialog
            {
                XamlRoot = xamlRoot,
                OnSubmitAsync = async payload =>
                {
                    await periodsPage.ViewModel.CreatePeriodCommand.ExecuteAsync(payload);
                }
            };

            await dialog.ShowAsync();
            return;
        }

        SetStatus("● Membuat entri baru...");
    }
}