using AumoDesktop.Services;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Services.Updates;

public sealed partial class UpdateWizardDialog
{
    private readonly string _currentVersion;
    private readonly Action<string> _setStatus;
    private readonly CancellationTokenSource _cts = new();
    private UpdateInfo? _update;
    private bool _isCompleted;

    public UpdateWizardDialog(string currentVersion, Action<string> setStatus)
    {
        _currentVersion = currentVersion;
        _setStatus = setStatus;
        InitializeLayout();
        PrimaryButtonClick += OnPrimaryButtonClick;
        Closing += OnClosing;
    }

    private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        if (!_isCompleted && _progressBar.Visibility == Visibility.Visible && !_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }
    }
}