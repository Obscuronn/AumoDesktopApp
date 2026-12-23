using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AumoDesktop.Extensions;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AumoDesktop;

public partial class App
{
    /// <summary>
    /// Mengambil tema yang sedang aktif saat ini (default: Dark).
    /// </summary>
    public ElementTheme CurrentTheme { get; private set; } = ElementTheme.Dark;

    /// <summary>
    /// Mengubah tema aplikasi secara dinamis (Default: Dark) dan menyimpannya secara lokal.
    /// </summary>
    public void SetTheme(ElementTheme theme)
    {
        CurrentTheme = theme;

        if (RootFrame is not null)
        {
            RootFrame.RequestedTheme = theme;
        }
        else if (_window?.Content is FrameworkElement rootElement)
        {
            rootElement.RequestedTheme = theme;
        }

        AppLocalSettings.SetString(ThemeSettingKey, theme.ToString());
    }

    /// <summary>
    /// Membaca preferensi tema dari LocalSettings. Jika belum pernah diatur, kembalikan Dark.
    /// </summary>
    private static ElementTheme GetSavedTheme()
    {
        var themeName = AppLocalSettings.GetString(ThemeSettingKey);
        return themeName is not null && Enum.TryParse<ElementTheme>(themeName, out var parsedTheme)
            ? parsedTheme
            : ElementTheme.Dark;
    }
}