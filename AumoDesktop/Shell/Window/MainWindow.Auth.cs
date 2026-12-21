using System;
using System.Threading.Tasks;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop;

public sealed partial class MainWindow
{
    private NavigationView MainNavigation =>
        (Content as FrameworkElement)?.FindName(nameof(MainNavigation)) as NavigationView
        ?? throw new InvalidOperationException("MainNavigation was not found in the window content.");

    private void ShowLogin(string? errorMessage = null)
    {
        MainNavigation.IsPaneOpen = false;
        RibbonHost.Visibility = Visibility.Collapsed;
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
        RibbonHost.Visibility = Visibility.Visible;
        RibbonHost.SelectHome();
        ShowHome();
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