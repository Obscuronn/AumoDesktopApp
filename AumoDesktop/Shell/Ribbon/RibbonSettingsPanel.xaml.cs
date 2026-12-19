using AumoDesktop.Features.About;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Ribbon;

public sealed partial class RibbonSettingsPanel : UserControl
{
    public event EventHandler<string>? CommandInvoked;

    public RibbonSettingsPanel()
    {
        InitializeComponent();
        CommandInvoked += OnCommandInvoked;
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is RibbonButton button)
        {
            CommandInvoked?.Invoke(this, button.CommandId);
        }
    }

    private async void OnCommandInvoked(object? sender, string commandId)
    {
        if (commandId != "about")
        {
            return;
        }

        var dialog = new AboutDialog { XamlRoot = XamlRoot };
        await dialog.ShowAsync();
    }
}
