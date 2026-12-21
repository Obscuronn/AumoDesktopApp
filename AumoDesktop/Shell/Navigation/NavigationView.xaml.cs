using System;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop.Shell.Navigation;

/// <summary>Shell navigasi utama yang membungkus NavigationView, Frame, dan RibbonView.</summary>
public sealed partial class RibbonNavigationView : UserControl
{
    private const string LogContext = "RibbonNavigationView";
    private bool _isReady;

    /// <summary>Dipicu saat tombol ribbon diklik; nilainya id dari RibbonCommand.</summary>
    public event EventHandler<string>? CommandInvoked;

    /// <summary>Dipicu setelah tab ribbon berganti dan panel tombol sudah disesuaikan.</summary>
    public event EventHandler<RibbonTabChangedEventArgs>? TabChanged;

    /// <summary>Dipicu saat item pada RootNavigationView dipilih; nilainya Tag tujuan.</summary>
    public event EventHandler<string>? NavigationRequested;

    public RibbonNavigationView()
    {
        InitializeComponent();
        RibbonBar.CommandInvoked += OnRibbonCommandInvoked;
        RibbonBar.TabChanged += OnRibbonTabChanged;
        _isReady = true;
        Log.Debug("[{Context}] Initialized with RibbonBar and ContentFrame.", LogContext);
    }

    /// <summary>Memilih tab Beranda dan menampilkan panel tombolnya.</summary>
    public void SelectHome()
    {
        Log.Debug("[{Context}] SelectHome -> RibbonBar.SelectHome()", LogContext);
        RibbonBar.SelectHome();
    }

    private void NavigationView_SelectionChanged9(
        NavigationView sender,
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
            Log.Debug("[{Context}] NavigationRequested: {Tag}", LogContext, tag);
            NavigationRequested?.Invoke(this, tag);
        }
    }

    private void OnRibbonCommandInvoked(object? sender, string command)
    {
        Log.Debug("[{Context}] CommandInvoked: {Command}", LogContext, command);
        CommandInvoked?.Invoke(this, command);
    }

    private void OnRibbonTabChanged(object? sender, RibbonTabChangedEventArgs e) =>
        TabChanged?.Invoke(this, e);
}