using System;
using AumoDesktop.Features.Auth.Services;
using AumoDesktop.Features.Auth.Views;
using AumoDesktop.Features.Periods.Views;
using AumoDesktop.Features.Shared.Http;
using AumoDesktop.Services.Api;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using AumoDesktop.Services.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Serilog;

namespace AumoDesktop;

public sealed partial class MainWindow : Window
{
    private const string LogContext = "MainWindow";
    private static readonly ILogger Log = Serilog.Log.ForContext<MainWindow>();

    private bool _hasCheckedUpdate;
    private bool _isHandlingSessionExpired;
    private EventHandler<object>? _ribbonTabChangedHandler;
    private UpdateCoordinator? _updates;
    private readonly ApiService _api = App.Current.Services.GetRequiredService<ApiService>();
    private readonly ITokenStore _tokenStore = App.Current.Services.GetRequiredService<ITokenStore>();
    private readonly IAuthService _auth = App.Current.Services.GetRequiredService<IAuthService>();
    private PeriodsPage? _periodsPage;
    private LoginPage? _loginPage;

    public MainWindow() => InitializeWindow();
}