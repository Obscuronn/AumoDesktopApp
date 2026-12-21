using System;
using AumoDesktop.Services;
using Microsoft.UI.Xaml;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        AppLogger.Info("MainWindow ditutup, melakukan flush log.", LogContext);
        _tokenStore.SessionExpired -= TokenStore_SessionExpired;
        AppLogger.FlushAndClose();
    }

    private void TokenStore_SessionExpired(object? sender, EventArgs e)
    {
        // Pemanggilan HTTP sering berjalan di background thread; pastikan manipulasi UI masuk ke UI thread
        DispatcherQueue.TryEnqueue(() =>
        {
            if (_isHandlingSessionExpired)
            {
                return;
            }

            _isHandlingSessionExpired = true;
            try
            {
                const string message = "Sesi berakhir, silakan masuk kembali.";
                AppLogger.Warn("TokenStore SessionExpired terpicu; membersihkan sesi dan mengarahkan ke Login.", LogContext);
                _auth.ClearSession();
                SessionStorageService.ClearSession();
                ShowLogin(message);
                SetStatus($"● {message}");
            }
            finally
            {
                _isHandlingSessionExpired = false;
            }
        });
    }

    private async void RootElement_Loaded(object sender, RoutedEventArgs e)
    {
        if (_hasCheckedUpdate)
        {
            return;
        }

        _hasCheckedUpdate = true;

        AppLogger.Info("Memulai pemulihan sesi saat startup.", LogContext);
        SetStatus("● Memulihkan sesi...");

        var (isRestored, errorMessage) = await _auth.RestoreSessionAsync();

        if (isRestored)
        {
            AppLogger.Info("Pemulihan sesi berhasil, masuk ke aplikasi.", LogContext);
            EnterApp();
        }
        else
        {
            AppLogger.Warn($"Pemulihan sesi gagal (isRestored=false). Error={errorMessage ?? "<none>"}", LogContext);
            ShowLogin(errorMessage);
        }

        await _updates.CheckAndPromptAsync(Content?.XamlRoot, isManualCheck: false);
    }
}