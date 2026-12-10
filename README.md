# Neatly Uninstaller

A minimal Windows application to uninstall programs and clean up their leftovers.

> [!IMPORTANT]
> This project is in early development and not usable yet.

## Planned Features

- Minimal, clean UI with light and dark themes
- List and uninstall installed Windows applications
- Scan for leftover files, folders and registry keys
- Support for Microsoft Store apps
- Support for Steam games

## Requirements

- Windows 10 or newer
- [.NET 11 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/11.0) (or the .NET 11 SDK for building)

## Building

```powershell
dotnet build Neatly.Uninstaller.slnx
dotnet run --project src/Neatly.Uninstaller.App
```
