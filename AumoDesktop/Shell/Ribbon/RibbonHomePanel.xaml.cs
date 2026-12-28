using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Ribbon;

public sealed partial class RibbonHomePanel : UserControl
{
    public event EventHandler<string>? CommandInvoked;

    public RibbonHomePanel()
    {
        InitializeComponent();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is RibbonButton { CommandId: { Length: > 0 } commandId })
        {
            CommandInvoked?.Invoke(this, commandId);
        }
    }
}