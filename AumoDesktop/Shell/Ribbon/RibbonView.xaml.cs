using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Ribbon;

/// <summary>Ribbon utama: baris tab + panel tombol per tab + navigasi NavigationView.</summary>
public sealed partial class RibbonView : UserControl
{
    private readonly bool _isReady;

    /// <summary>Dipicu saat tombol ribbon diklik; nilainya id dari RibbonCommand.</summary>
    public event EventHandler<string>? CommandInvoked;

    /// <summary>Dipicu setelah tab berganti dan panel tombol sudah disesuaikan.</summary>
    public event EventHandler<RibbonTabChangedEventArgs>? TabChanged;

    /// <summary>Dipicu saat item pada nvSample9 dipilih; nilainya Tag halaman tujuan.</summary>
    public event EventHandler<string>? NavigationRequested;

    public RibbonView()
    {
        InitializeComponent();
        _isReady = true;
    }

    /// <summary>Memilih tab Beranda dan menampilkan panel tombolnya.</summary>
    public void SelectHome()
    {
        RibbonTabs.SelectedItem = HomeTab;
        ShowPanel("home");
    }

    /// <summary>Menavigasi Frame internal nvSample9 ke tipe halaman yang diberikan.</summary>
    public bool NavigateFrame(Type pageType, object? parameter = null)
    {
        return contentFrame9.Navigate(pageType, parameter);
    }

    private void ShowPanel(string? tag)
    {
        RibbonHome.Visibility = tag == "home" ? Visibility.Visible : Visibility.Collapsed;
        RibbonPeriods.Visibility = tag == "periods" ? Visibility.Visible : Visibility.Collapsed;
        RibbonCoa.Visibility = tag == "coa" ? Visibility.Visible : Visibility.Collapsed;
        RibbonReport.Visibility = tag == "report" ? Visibility.Visible : Visibility.Collapsed;
        RibbonSettings.Visibility = tag == "settings" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RibbonTabs_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        // Event ini dapat terpicu saat InitializeComponent, sebelum panel terisi
        if (!_isReady)
        {
            return;
        }

        if (sender.SelectedItem is not SelectorBarItem selected)
        {
            return;
        }

        string? tag = selected.Tag?.ToString();
        ShowPanel(tag);
        TabChanged?.Invoke(this, new RibbonTabChangedEventArgs(tag, selected.Text));
    }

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

    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        CommandInvoked?.Invoke(this, RibbonCommand.Logout);
    }

    private void OnPanelCommand(object? sender, string command)
    {
        CommandInvoked?.Invoke(this, command);
    }
}