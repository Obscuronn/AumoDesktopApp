using System;
using System.Threading.Tasks;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.Dialogs;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Services.Github;

namespace AumoDesktop;

public sealed partial class MainWindow
{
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