using System;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private void EnterApp()
    {
        if (_isEnteringApp)
        {
            Log.Debug("[{Context}] EnterApp diabaikan karena sedang berjalan.", LogContext);
            return;
        }

        _isEnteringApp = true;

        try
        {
            if (_loginPage is not null)
            {
                _loginPage.LoginSucceeded -= OnLoginSucceeded;
                _loginPage = null;
            }

            if (MainNavigation is not null)
            {
                MainNavigation.ClearFrame();
                if (MainNavigation.Ribbon is not null)
                {
                    MainNavigation.Ribbon.Visibility = Visibility.Visible;
                }
                MainNavigation.Visibility = Visibility.Visible;

                Log.Information(
                    "[{Context}] EnterApp menampilkan workspace (ribbon={RibbonVisibility}, nav={NavVisibility})",
                    LogContext,
                    MainNavigation.Ribbon?.Visibility,
                    MainNavigation.Visibility);
            }

            bool enqueued = DispatcherQueue.TryEnqueue(() =>
            {
                try
                {
                    Log.Debug("[{Context}] EnterApp: memilih tab Home.", LogContext);
                    MainNavigation?.Ribbon?.SelectHome();

                    string version = GitHubUpdateService.GetCurrentVersionString();
                    SetStatus($"● Siap | Versi: v{version} | Server: {ApiConfig.BaseUrl}");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "[{Context}] Gagal memuat workspace awal di EnterApp.", LogContext);
                    SetStatus($"● Gagal memuat workspace | Server: {ApiConfig.BaseUrl}");
                }
                finally
                {
                    _isEnteringApp = false;
                }
            });

            if (!enqueued)
            {
                _isEnteringApp = false;
                Log.Warning("[{Context}] DispatcherQueue.TryEnqueue gagal; memilih tab Home langsung.", LogContext);
                MainNavigation?.Ribbon?.SelectHome();

                string version = GitHubUpdateService.GetCurrentVersionString();
                SetStatus($"● Siap | Versi: v{version} | Server: {ApiConfig.BaseUrl}");
            }
        }
        catch
        {
            _isEnteringApp = false;
            throw;
        }
    }
}