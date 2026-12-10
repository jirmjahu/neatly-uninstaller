namespace Neatly.Uninstaller.Core.Applications;

public interface IApplicationScanner
{
    IReadOnlyList<InstalledApplication> Scan();
}
