using System;
using AumoDesktop.Services.Github;
using AumoDesktop.Services.Updates;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Services.Updates;

public sealed partial class UpdateWizardDialog : ContentDialog, IDisposable
{
    private readonly StackPanel _rootPanel = new() { Width = 440, Spacing = 12 };
    private readonly TextBlock _stepIndicator = new() { Opacity = 0.75 };
    private readonly TextBlock _bodyText = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ScrollViewer _notesViewer = new() { MaxHeight = 200, Visibility = Visibility.Collapsed };
    private readonly TextBlock _notesText = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ProgressBar _progressBar = new() { Minimum = 0, Maximum = 100, Visibility = Visibility.Collapsed };
    private readonly TextBlock _progressText = new() { Visibility = Visibility.Collapsed };
    private readonly CheckBox _ackCheck = new()
    {
        Content = "Saya mengerti aplikasi akan menutup otomatis untuk memasang pembaruan.",
        Visibility = Visibility.Collapsed
    };

    public void Dispose() => _cts?.Dispose();

    private void InitializeLayout()
    {
        Title = "Wizard Pembaruan AumoDesktop";
        CloseButtonText = "Tutup";
        DefaultButton = ContentDialogButton.Primary;
        _notesViewer.Content = _notesText;

        _rootPanel.Children.Add(_stepIndicator);
        _rootPanel.Children.Add(_bodyText);
        _rootPanel.Children.Add(_notesViewer);
        _rootPanel.Children.Add(_ackCheck);
        _rootPanel.Children.Add(_progressBar);
        _rootPanel.Children.Add(_progressText);
        Content = _rootPanel;
    }

    private void SetStep(UpdateWizardStep step, string message)
    {
        _bodyText.Text = message;
        _notesViewer.Visibility = _ackCheck.Visibility = Visibility.Collapsed;
        _progressBar.Visibility = _progressText.Visibility = Visibility.Collapsed;
        (string ind, string pri, bool enabled, bool indet, bool notes, bool ack, bool prog) = step switch
        {
            UpdateWizardStep.Checking => ("Langkah 1 dari 3 • Pengecekan", "", false, true, false, false, true),
            UpdateWizardStep.Available => ("Langkah 2 dari 3 • Konfirmasi Rilis", "Unduh & Pasang", true, false, true, true, false),
            UpdateWizardStep.Downloading => ("Langkah 3 dari 3 • Mengunduh", "Memproses...", false, false, false, false, true),
            UpdateWizardStep.Installing => ("Selesai • Pemasangan", "", false, true, false, false, true),
            UpdateWizardStep.UpToDate => ("Selesai", "", false, false, false, false, false),
            _ => ("Kendala", _update is null ? "" : "Coba Lagi", _update is not null, false, false, false, false)
        };
        _stepIndicator.Text = ind;
        PrimaryButtonText = pri;
        IsPrimaryButtonEnabled = enabled;
        _progressBar.IsIndeterminate = indet;
        _notesViewer.Visibility = notes ? Visibility.Visible : Visibility.Collapsed;
        _ackCheck.Visibility = ack ? Visibility.Visible : Visibility.Collapsed;
        _progressBar.Visibility = _progressText.Visibility = prog ? Visibility.Visible : Visibility.Collapsed;
        if (notes)
        {
            _notesText.Text = string.IsNullOrWhiteSpace(_update?.ReleaseNotes) ? "(Tidak ada catatan rilis)" : _update.ReleaseNotes;
        }
        if (step == UpdateWizardStep.Downloading) { _progressBar.Value = 0; _progressText.Text = "Menghubungkan ke GitHub... 0%"; }
    }
}