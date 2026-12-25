using System;
using System.Threading.Tasks;
using AumoDesktop;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Features.Periods.Dialogs;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Services;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Ribbon;
using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml.Controls;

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

            // Periods: pastikan rute aktif dulu, lalu jalankan aksi
            case RibbonCommand.RefreshPeriods:
                NavigateTo(AppRoute.Periods, source: "Ribbon.RefreshPeriods");
                await RefreshPeriodsAsync();
                break;

            // COA: pastikan rute aktif dulu sebelum menjalankan aksi COA
            case RibbonCommand.RefreshCoa:
                await RunCoaCommandAsync(
                    "● Memuat ulang daftar akun (COA)...",
                    ensureRoute: true,
                    async page =>
                    {
                        await page.RefreshAsync();
                        SetStatus("● Daftar akun (COA) diperbarui.");
                    });
                break;
            case RibbonCommand.ImportCoa:
                NavigateTo(AppRoute.ChartOfAccounts, source: "Ribbon.ImportCoa");
                SetStatus("● Impor COA belum tersedia.");
                break;
            case RibbonCommand.AddCoa:
                await RunCoaCommandAsync(
                    "● Membuka form tambah akun (COA)...",
                    ensureRoute: true,
                    page => page.AddAccountAsync());
                break;
            case RibbonCommand.EditCoa:
                await RunCoaCommandAsync(
                    "● Membuka form ubah akun (COA)...",
                    ensureRoute: false,
                    async page =>
                    {
                        if (!await page.EditSelectedAsync())
                        {
                            SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                        }
                    });
                break;
            case RibbonCommand.DeleteCoa:
                await RunCoaCommandAsync(
                    "● Menghapus akun (COA) terpilih...",
                    ensureRoute: false,
                    async page =>
                    {
                        if (!await page.DeleteSelectedAsync())
                        {
                            SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                        }
                    });
                break;

            case RibbonCommand.Logout:
                await LogoutAsync();
                break;
            case RibbonCommand.ComingSoon:
                SetStatus("● Fitur ini belum tersedia.");
                break;
        }
    }

    // Ambil halaman aktif langsung dari Frame di WorkspaceHost (tanpa scan VisualTreeHelper)
    private object? GetActiveWorkspacePage() =>
        TryGetWorkspaceFrame(nameof(GetActiveWorkspacePage), out Frame frame)
            ? frame.Content
            : null;

    private bool NavigateTo(AppRoute route, string source)
    {
        if (!TryGetWorkspaceFrame(source, out Frame frame))
        {
            return false;
        }

        var pageType = route switch
        {
            AppRoute.Periods => typeof(PeriodsPage),
            AppRoute.ChartOfAccounts => typeof(ChartOfAccountsPage),
            _ => null
        };

        return pageType is not null && frame.Navigate(pageType);
    }

    // Untuk Refresh/Add: buka rute COA dulu bila belum aktif.
    // Untuk Edit/Delete: tetap mensyaratkan baris terpilih di halaman COA yang sedang tampil.
    private async Task RunCoaCommandAsync(
        string statusText,
        bool ensureRoute,
        Func<ChartOfAccountsPage, Task> action)
    {
        if (ensureRoute && GetActiveWorkspacePage() is not ChartOfAccountsPage)
        {
            if (!NavigateTo(AppRoute.ChartOfAccounts, source: "Ribbon.Coa"))
            {
                return;
            }
        }

        if (GetActiveWorkspacePage() is not ChartOfAccountsPage page)
        {
            SetStatus("● Buka halaman Daftar Akun (COA) terlebih dahulu.");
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