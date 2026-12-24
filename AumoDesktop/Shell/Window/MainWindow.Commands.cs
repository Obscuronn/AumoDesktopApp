using System;
using System.Threading.Tasks;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.Dialogs;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Reports.FinancialStatements.Views;
using AumoDesktop.Features.Reports.TrialBalances.Views;
using AumoDesktop.Features.Reports.Worksheet;
using AumoDesktop.Services;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    // Satu pintu untuk semua tombol ribbon (lihat RibbonCommand)
    private async void OnRibbonCommand(object? sender, object command)
    {
        var commandKey = command as string ?? command?.ToString();
        if (string.IsNullOrWhiteSpace(commandKey))
        {
            return;
        }

        switch (commandKey)
        {
            case RibbonCommand.New:
                await NewAsync();
                break;
            case RibbonCommand.Save:
                await SaveAsync();
                break;
            case RibbonCommand.Sync:
                await SyncAsync();
                break;
            case RibbonCommand.CheckUpdate:
                await _updates.CheckAndPromptAsync(Content?.XamlRoot, isManualCheck: true);
                break;
            case RibbonCommand.RefreshPeriods:
                await RefreshPeriodsAsync();
                break;
            case RibbonCommand.RefreshCoa:
                await RunCoaCommandAsync("● Memuat ulang daftar akun (COA)...", async page =>
                {
                    await page.RefreshAsync();
                    SetStatus("● Daftar akun (COA) diperbarui.");
                });
                break;
            case RibbonCommand.ImportCoa:
                SetStatus("● Impor COA belum tersedia.");
                break;
            case RibbonCommand.AddCoa:
                await RunCoaCommandAsync("● Membuka form tambah akun (COA)...", page => page.AddAccountAsync());
                break;
            case RibbonCommand.EditCoa:
                await RunCoaCommandAsync("● Membuka form ubah akun (COA)...", async page =>
                {
                    if (!await page.EditSelectedAsync())
                    {
                        SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                    }
                });
                break;
            case RibbonCommand.DeleteCoa:
                await RunCoaCommandAsync("● Menghapus akun (COA) terpilih...", async page =>
                {
                    if (!await page.DeleteSelectedAsync())
                    {
                        SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                    }
                });
                break;

            // Trial Balances (Neraca Saldo)
            case RibbonCommand.UnadjustedTrialBalance:
                await ShowReportPageAsync<UnadjustedTrialBalancePage>(
                    "Unadjusted Trial Balance",
                    p => p.ViewModel.LoadAsync());
                break;
            case RibbonCommand.AdjustedTrialBalance:
                await ShowReportPageAsync<AdjustedTrialBalancePage>(
                    "Adjusted Trial Balance",
                    p => p.ViewModel.LoadAsync());
                break;
            case RibbonCommand.PostClosingTrialBalance:
                await ShowReportPageAsync<PostClosingTrialBalancePage>(
                    "Post-Closing Trial Balance",
                    p => p.ViewModel.LoadAsync());
                break;

            case RibbonCommand.Worksheet:
                await ShowReportPageAsync<WorksheetPage>(
                    "Worksheet",
                    p => p.ViewModel.LoadAsync());
                break;

            // Financial Statements (Laporan Keuangan)
            case RibbonCommand.IncomeStatement:
                await ShowReportPageAsync<IncomeStatementPage>(
                    "Laporan Laba Rugi",
                    p => p.ViewModel.LoadAsync());
                break;
            case RibbonCommand.RetainedEarnings:
                await ShowReportPageAsync<RetainedEarningsPage>(
                    "Laporan Laba Ditahan",
                    p => p.ViewModel.LoadAsync());
                break;
            case RibbonCommand.CashFlow:
                await ShowReportPageAsync<StatementOfCashFlowPage>(
                    "Laporan Arus Kas",
                    p => p.ViewModel.LoadAsync());
                break;
            case RibbonCommand.FinancialPosition:
                await ShowReportPageAsync<StatementOfFinancialPositionPage>(
                    "Laporan Posisi Keuangan (Neraca)",
                    p => p.ViewModel.LoadAsync());
                break;

            case RibbonCommand.Logout:
                await LogoutAsync();
                break;
            case RibbonCommand.ComingSoon:
                SetStatus("● Fitur ini belum tersedia.");
                break;
        }
    }

    // Ambil halaman aktif dari Frame di dalam AppNavigationView
    private object? GetActiveWorkspacePage() => FindFrameContent(MainNavigation);

    private static object? FindFrameContent(DependencyObject element)
    {
        if (element is Frame frame)
        {
            return frame.Content;
        }

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(element); index++)
        {
            var content = FindFrameContent(VisualTreeHelper.GetChild(element, index));
            if (content is not null)
            {
                return content;
            }
        }

        return null;
    }

    // Perintah COA hanya berlaku saat halaman Chart Of Accounts sedang tampil
    private async Task RunCoaCommandAsync(string statusText, Func<ChartOfAccountsPage, Task> action)
    {
        if (GetActiveWorkspacePage() is not ChartOfAccountsPage page)
        {
            return;
        }

        SetStatus(statusText);
        await action(page);
    }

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

    private async Task SyncAsync()
    {
        SetStatus("● Menyinkronkan data...");

        switch (GetActiveWorkspacePage())
        {
            case PeriodsPage periodsPage:
                await periodsPage.ViewModel.FetchPeriodsCommand.ExecuteAsync(null);
                break;
            case ChartOfAccountsPage coaPage:
                await coaPage.RefreshAsync();
                break;
        }

        SetStatus($"● Sinkronisasi selesai | Versi: v{GitHubUpdateService.GetCurrentVersionString()}");
    }

    private async Task SaveAsync()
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