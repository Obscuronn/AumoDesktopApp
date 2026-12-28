using System;
using System.Threading.Tasks;
using AumoDesktop.Features.ChartOfAccounts.Views;
using AumoDesktop.Shell.Ribbon;
using AumoDesktop.Shell.Routing;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    // COA: pastikan rute aktif dulu sebelum menjalankan aksi yang membutuhkan rute
    private Task HandleCoaRibbonCommandAsync(string commandKey) => commandKey switch
    {
        RibbonCommand.RefreshCoa => RunCoaCommandAsync(
            "● Memuat ulang daftar akun (COA)...",
            ensureRoute: true,
            async page =>
            {
                await page.RefreshAsync();
                SetStatus("● Daftar akun (COA) diperbarui.");
            }),

        RibbonCommand.ImportCoa => Task.FromResult(SetImportCoaStatus()),

        RibbonCommand.AddCoa => RunCoaCommandAsync(
            "● Membuka form tambah akun (COA)...",
            ensureRoute: true,
            page => page.AddAccountAsync()),

        RibbonCommand.EditCoa => RunCoaCommandAsync(
            "● Membuka form ubah akun (COA)...",
            ensureRoute: false,
            async page =>
            {
                if (!await page.EditSelectedAsync())
                {
                    SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                }
            }),

        RibbonCommand.DeleteCoa => RunCoaCommandAsync(
            "● Menghapus akun (COA) terpilih...",
            ensureRoute: false,
            async page =>
            {
                if (!await page.DeleteSelectedAsync())
                {
                    SetStatus("● Pilih satu akun pada tabel terlebih dahulu.");
                }
            }),

        _ => Task.CompletedTask
    };

    private bool SetImportCoaStatus()
    {
        NavigateTo(AppRoute.ChartOfAccounts, source: "Ribbon.ImportCoa");
        SetStatus("● Impor COA belum tersedia.");
        return true;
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
}