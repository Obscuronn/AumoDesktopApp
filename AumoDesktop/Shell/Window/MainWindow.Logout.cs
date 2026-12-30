using System;
using System.Threading.Tasks;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Shared.Http;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private async Task LogoutAsync()
    {
        Log.Information("[{Context}] LogoutAsync dimulai.", LogContext);
        SetStatus("● Keluar dari akun...");

        try
        {
            await _auth.LogoutAsync();
            Log.Information("[{Context}] Logout server berhasil.", LogContext);
        }
        catch (Exception ex)
        {
            // Sesi lokal tetap dibersihkan walau server tidak merespons
            Log.Warning(ex, "[{Context}] Logout server gagal, bersihkan sesi lokal.", LogContext);
            _auth.ClearSession();
            SessionStorageService.ClearSession();
        }

        ShowLogin();
    }
}