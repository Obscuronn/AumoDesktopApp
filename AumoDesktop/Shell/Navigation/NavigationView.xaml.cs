using System;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Navigation;

/// <summary>Shell navigasi utama yang membungkus NavigationView dan Frame.</summary>
public sealed partial class NavigationView : UserControl
{
    private const string LogContext = "NavigationView";
    private bool _isReady;

    /// <summary>Dipicu saat item pada RootNavigationView dipilih; nilainya Tag tujuan.</summary>
    public event EventHandler<string>? NavigationRequested;

    public NavigationView()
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
}