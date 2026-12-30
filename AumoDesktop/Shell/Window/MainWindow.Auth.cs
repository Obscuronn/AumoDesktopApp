using System;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Services.Api;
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
}