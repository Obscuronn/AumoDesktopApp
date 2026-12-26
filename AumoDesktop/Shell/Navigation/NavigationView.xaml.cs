using System;
using AumoDesktop;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Navigation;

public sealed partial class AppNavigationView : UserControl
{
    public Frame? CurrentFrame => FindName("ContentFrame") as Frame;
    private const string LogContext = "AppNavigationView";
    private bool _isReady;

    public event EventHandler<string>? NavigationRequested;
    public event EventHandler<object>? RibbonCommandInvoked;
    public event EventHandler<object>? RibbonTabChanged;

    public RibbonView? Ribbon => FindName("RibbonHost") as RibbonView;

    public AppNavigationView()
    {
        InitializeComponent();
        _isReady = true;
        Log.Debug("[{Context}] Initialized with ContentFrame.", LogContext);
    }

    private void NavigationView_SelectionChanged9(
        Microsoft.UI.Xaml.Controls.NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (!_isReady || args.IsSettingsSelected)
        {
            return;
        }

        if (args.SelectedItem is NavigationViewItem item &&
            item.Tag is string tag &&
            !string.IsNullOrWhiteSpace(tag))
        {
            sender.Header = item.Content?.ToString() ?? string.Empty;
            NavigationRequested?.Invoke(this, tag);
        }
    }

    private void OnRibbonCommand(object sender, object e) => RibbonCommandInvoked?.Invoke(this, e);

    private void OnRibbonTabChanged(object sender, object e) => RibbonTabChanged?.Invoke(this, e);
}