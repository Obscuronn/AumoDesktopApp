using System;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using AumoDesktop.Shell.Ribbon;
using AumoDesktop.Shell.Routing;
using AumoDesktop.Shell.Status;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private bool _isEnteringApp;

    public dynamic? MainNavigation { get; private set; }

    private void ShowLogin(string? errorMessage = null)
    {
        bool hasError = !string.IsNullOrWhiteSpace(errorMessage);
        Log.Information(
            "[{Context}] ShowLogin dipanggil (hasError={HasError}, ribbon={RibbonVisibility}, nav={NavVisibility})",
            LogContext,
            hasError,
            Visibility.Collapsed,
            Visibility.Visible);

        _isEnteringApp = false;
        if (MainNavigation?.Ribbon is not null)
        {
            MainNavigation.Ribbon.Visibility = Visibility.Collapsed;
        }
        MainNavigation?.Visibility = Visibility.Visible;
        _periodsPage = null;

        if (_loginPage is not null)
        {
            _loginPage.LoginSucceeded -= OnLoginSucceeded;
        }

        _loginPage = new LoginPage();
        _loginPage.LoginSucceeded += OnLoginSucceeded;

        if (hasError)
        {
            if (_loginPage.ViewModel is not null && errorMessage is not null)
            {
                _loginPage.ViewModel.ErrorMessage = errorMessage;
            }

            Log.Warning("[{Context}] Login gagal/ditampilkan dengan pesan: {ErrorMessage}", LogContext, errorMessage);
        }

        if (_loginPage is not null && MainNavigation is not null)
        {
            MainNavigation.Content = _loginPage;
        }

        string statusText = hasError
            ? $"● {errorMessage} | Server: {ApiConfig.BaseUrl}"
            : $"● Silakan masuk | Server: {ApiConfig.BaseUrl}";
        SetStatus(statusText);
    }

    private void OnLoginSucceeded(object? sender, EventArgs e)
    {
        Log.Information("[{Context}] OnLoginSucceeded diterima, masuk ke aplikasi.", LogContext);
        EnterApp();
    }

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

            // Jadwalkan navigasi awal setelah layout pass Visibility selesai agar tidak memblokir UI thread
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