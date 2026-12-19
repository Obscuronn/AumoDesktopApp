using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Features.About;

public sealed partial class AboutDialog : ContentDialog
{
    private readonly string _version = "6.1.1";
    private bool _isChecking;

    public AboutDialog()
    {
        InitializeComponent();
        UpdateStatusCard(false, false, string.Empty);
        Opened += async (_, _) => await RefreshVersionInfoAsync();
    }

    private async void OnRefreshClick(object sender, RoutedEventArgs e)
        => await RefreshVersionInfoAsync();

    private async Task RefreshVersionInfoAsync()
    {
        if (_isChecking)
        {
            return;
        }

        SetCheckingState(true, "Memuat informasi versi aplikasi...", false);

        try
        {
            // TODO: Ganti dengan panggilan service/hook pengecekan versi rilis
            await Task.Delay(500);
            SetCheckingState(false, $"Aumo Finance Desktop v{_version} — berjalan di Windows.", false);
        }
        catch
        {
            SetCheckingState(false, "Gagal memuat informasi versi.", true);
        }
    }

    private void SetCheckingState(bool checking, string message, bool isError)
    {
        _isChecking = checking;
        if (FindName("RefreshButton") is Button refreshButton)
        {
            refreshButton.IsEnabled = !checking;
        }
        if (FindName("RefreshIcon") is FrameworkElement refreshIcon)
        {
            refreshIcon.Visibility = checking ? Visibility.Collapsed : Visibility.Visible;
        }
        if (FindName("RefreshRing") is ProgressRing refreshRing)
        {
            refreshRing.IsActive = checking;
            refreshRing.Visibility = checking ? Visibility.Visible : Visibility.Collapsed;
        }
        if (FindName("RefreshText") is TextBlock refreshText)
        {
            refreshText.Text = checking ? "Memuat..." : "Muat Ulang Info";
        }

        UpdateStatusCard(checking, isError, message);
    }

    private void UpdateStatusCard(bool checking, bool isError, string message)
    {
        if (FindName("StatusCard") is not FrameworkElement statusCard)
        {
            return;
        }

        statusCard.GetType()
            .GetMethod("UpdateStatus")?
            .Invoke(statusCard, new object[] { _version, checking, isError, message });
    }
}