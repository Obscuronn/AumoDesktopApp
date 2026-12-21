using System;
using AumoDesktop.Shell.Ribbon;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Navigation;

/// <summary>Shell navigasi utama yang membungkus NavigationView, Frame, dan RibbonView.</summary>
public sealed partial class RibbonNavigationView : UserControl
{
    private readonly bool _isReady;

    /// <summary>Dipicu saat tombol ribbon diklik; nilainya id dari RibbonCommand.</summary>
    public event EventHandler<string>? CommandInvoked;

    /// <summary>Dipicu setelah tab ribbon berganti dan panel tombol sudah disesuaikan.</summary>
    public event EventHandler<RibbonTabChangedEventArgs>? TabChanged;

    /// <summary>Dipicu saat item pada nvSample9 dipilih; nilainya Tag halaman tujuan.</summary>
    public event EventHandler<string>? NavigationRequested;

    public RibbonNavigationView()
    {
        InitializeComponent();
        _isReady = true;
    }

    /// <summary>Memilih tab Beranda dan menampilkan panel tombolnya.</summary>
    public void SelectHome() => RibbonBar.SelectHome();

    /// <summary>Menavigasi Frame internal nvSample9 ke tipe halaman yang diberikan.</summary>
    public bool NavigateFrame(Type pageType, object? parameter = null) =>
        contentFrame9.Navigate(pageType, parameter);

    private void NavigationView_SelectionChanged9(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (!_isReady)
        {
            return;
        }

        if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
        {
            nvSample9.Header = item.Content?.ToString() ?? string.Empty;
            NavigationRequested?.Invoke(this, tag);
        }
    }

    private void OnRibbonCommandInvoked(object? sender, string command) =>
        CommandInvoked?.Invoke(this, command);

    private void OnRibbonTabChanged(object? sender, RibbonTabChangedEventArgs e) =>
        TabChanged?.Invoke(this, e);
}