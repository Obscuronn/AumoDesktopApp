using AumoDesktop;
using AumoDesktop.Shell.Navigation;
using AumoDesktop.Shell.Routing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop.Shell.Ribbon;

public sealed partial class RibbonButton : UserControl
{
    public static readonly DependencyProperty GlyphProperty =
        DependencyProperty.Register(
            nameof(Glyph),
            typeof(string),
            typeof(RibbonButton),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(
            nameof(Label),
            typeof(string),
            typeof(RibbonButton),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty CommandIdProperty =
        DependencyProperty.Register(
            nameof(CommandId),
            typeof(string),
            typeof(RibbonButton),
            new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty RouteTagProperty =
        DependencyProperty.Register(
            nameof(RouteTag),
            typeof(string),
            typeof(RibbonButton),
            new PropertyMetadata(string.Empty));

    public string Glyph
    {
        get => (string)(GetValue(GlyphProperty) ?? string.Empty);
        set => SetValue(GlyphProperty, value ?? string.Empty);
    }

    public string Label
    {
        get => (string)(GetValue(LabelProperty) ?? string.Empty);
        set => SetValue(LabelProperty, value ?? string.Empty);
    }

    public string CommandId
    {
        get => (string)(GetValue(CommandIdProperty) ?? string.Empty);
        set => SetValue(CommandIdProperty, value ?? string.Empty);
    }

    /// <summary>
    /// Tag rute opsional (misalnya "periods", "coa") bila tombol memicu navigasi langsung.
    /// </summary>
    public string RouteTag
    {
        get => (string)(GetValue(RouteTagProperty) ?? string.Empty);
        set => SetValue(RouteTagProperty, value ?? string.Empty);
    }

    public event RoutedEventHandler? Click;

    public RibbonButton()
    {
        InitializeComponent();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e) => Click?.Invoke(this, e);
}