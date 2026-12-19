using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Features.About;

public sealed partial class AboutModalHeader : UserControl
{
    public event RoutedEventHandler? CloseRequested;

    public static readonly DependencyProperty VersionProperty =
        DependencyProperty.Register(
            nameof(Version),
            typeof(string),
            typeof(AboutModalHeader),
            new PropertyMetadata("6.1.1", OnVersionChanged));

    public string Version
    {
        get => (string)GetValue(VersionProperty);
        set => SetValue(VersionProperty, value);
    }

    public AboutModalHeader()
    {
        InitializeComponent();
        UpdateVersionLabel(Version);
    }

    private static void OnVersionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is AboutModalHeader control)
        {
            control.UpdateVersionLabel(e.NewValue as string ?? string.Empty);
        }
    }

    private void UpdateVersionLabel(string rawVersion)
    {
        var clean = rawVersion.TrimStart('v', 'V');
        if (FindName("VersionTextBlock") is TextBlock versionTextBlock)
        {
            versionTextBlock.Text = $"Versi Desktop {clean}";
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
        => CloseRequested?.Invoke(this, e);
}