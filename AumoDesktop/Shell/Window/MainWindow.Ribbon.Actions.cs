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

    private async Task NewAsync()
    {
        var xamlRoot = MainNavigation.XamlRoot ?? Content?.XamlRoot;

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

    private async Task PingRibbonAsync()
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

    private async Task SaveToServerAsync()
    {
        SetStatus("● Mengirim data ke server...");

        var payload = new
        {
            Client = "AumoDesktop",
            Timestamp = DateTime.UtcNow
        };

        var result = await _api.PostAsync<object, object>("api/data", payload);

        SetStatus(result.IsSuccess
            ? "● Data berhasil disimpan ke server."
            : $"● Gagal menyimpan: {result.ErrorMessage}");
    }
}