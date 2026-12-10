using System.Windows;
using Neatly.Uninstaller.App.Helpers;
using Neatly.Uninstaller.App.Themes;
using Neatly.Uninstaller.App.ViewModels;
using Neatly.Uninstaller.Win32.Applications;

namespace Neatly.Uninstaller.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var theme = Theme.Dark;
        new ThemeManager(Resources).Set(theme);

        var window = new MainWindow(new MainViewModel(new RegistryApplicationScanner()));
        TitleBar.SetDarkMode(window, theme == Theme.Dark);
        window.Show();
    }
}
