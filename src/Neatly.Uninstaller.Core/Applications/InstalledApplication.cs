namespace Neatly.Uninstaller.Core.Applications;

public sealed record InstalledApplication(
    string Name,
    string? Publisher,
    string? Version,
    string? InstallLocation,
    string? UninstallCommand);
