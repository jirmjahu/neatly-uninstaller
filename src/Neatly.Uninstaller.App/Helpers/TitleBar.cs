using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Neatly.Uninstaller.App.Helpers;

public static partial class TitleBar
{
    private const int UseImmersiveDarkMode = 20;

    public static void SetDarkMode(Window window, bool enabled)
    {
        var handle = new WindowInteropHelper(window).EnsureHandle();
        var value = enabled ? 1 : 0;
        DwmSetWindowAttribute(handle, UseImmersiveDarkMode, ref value, sizeof(int));
    }

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint window, int attribute, ref int value, int size);
}
