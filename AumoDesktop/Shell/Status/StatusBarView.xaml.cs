using System.Threading;
using AumoDesktop.Services.Api;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Status;

public sealed partial class StatusBarView : UserControl
{
    public enum BackendState
    {
        Connected,
        Connecting,
        Disconnected
    }

    private string _baseUrl = ApiConfig.BaseUrl;
    private string _route = "/";
    private CancellationTokenSource? _pingCts;

    public StatusBarView()
    {
        InitializeComponent();
        SetBackendRoute(_baseUrl, _route);
    }

    public void SetStatus(string text)
    {
        if (FindName("StatusText") is TextBlock statusText)
        {
            statusText.Text = text;
        }
    }
}