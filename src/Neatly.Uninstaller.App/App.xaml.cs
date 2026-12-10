using System.Windows;
using Neatly.Uninstaller.App.Themes;
using Neatly.Uninstaller.App.ViewModels;
using Neatly.Uninstaller.Win32.Applications;

namespace Neatly.Uninstaller.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        new ThemeManager(Resources).Set(Theme.Dark);
        new MainWindow(new MainViewModel(new RegistryApplicationScanner())).Show();
    }
}
