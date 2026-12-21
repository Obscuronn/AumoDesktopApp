using System;
using System.Threading.Tasks;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using Microsoft.UI.Xaml;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private void ShowLogin(string? errorMessage = null)
    {
        RibbonHost.Visibility = Visibility.Collapsed;
        MainNavigation.Visibility = Visibility.Visible;
        _periodsPage = null;

        if (_loginPage is not null)
        {
            _loginPage.LoginSucceeded -= OnLoginSucceeded;
        }

        _loginPage = new LoginPage();
        _loginPage.LoginSucceeded += OnLoginSucceeded;

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            _loginPage.ViewModel.ErrorMessage = errorMessage;
        }

        MainNavigation.Content = _loginPage;

        string statusText = string.IsNullOrWhiteSpace(errorMessage)
            ? $"● Silakan masuk | Server: {ApiConfig.BaseUrl}"
            : $"● {errorMessage} | Server: {ApiConfig.BaseUrl}";
        SetStatus(statusText);
    }

    private void OnLoginSucceeded(object? sender, EventArgs e)
    {
        EnterApp();
    }

    private void EnterApp()
    {
        if (_loginPage is not null)
        {
            _loginPage.LoginSucceeded -= OnLoginSucceeded;
            _loginPage = null;
        }

        MainNavigation.Content = null;
        RibbonHost.Visibility = Visibility.Visible;
        MainNavigation.Visibility = Visibility.Visible;

        ShowHome();
        RibbonHost.SelectHome();
        SetStatus($"● Siap | Versi: v{GitHubUpdateService.GetCurrentVersionString()} | Server: {ApiConfig.BaseUrl}");
    }

    private async Task LogoutAsync()
    {
        SetStatus("● Keluar dari akun...");

        try
        {
            await _auth.LogoutAsync();
        }
        catch
        {
            // Sesi lokal tetap dibersihkan walau server tidak merespons
            _auth.ClearSession();
            SessionStorageService.ClearSession();
        }

        ShowLogin();
    }
}