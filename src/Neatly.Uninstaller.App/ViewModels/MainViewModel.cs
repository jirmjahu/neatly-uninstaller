using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Neatly.Uninstaller.Core.Applications;

namespace Neatly.Uninstaller.App.ViewModels;

public sealed partial class MainViewModel(IApplicationScanner scanner) : ObservableObject
{
    private IReadOnlyList<InstalledApplication> _allApplications = [];

    public ObservableCollection<InstalledApplication> Applications { get; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenFolderCommand))]
    public partial InstalledApplication? SelectedApplication { get; set; }

    [ObservableProperty]
    public partial string SearchText { get; set; } = "";

    [ObservableProperty]
    public partial string Status { get; set; } = "";

    [RelayCommand]
    private async Task Refresh()
    {
        Status = "Scanning…";
        var applications = await Task.Run(scanner.Scan);
        _allApplications = applications.OrderBy(a => a.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
        ApplyFilter();
    }

    [RelayCommand(CanExecute = nameof(CanOpenFolder))]
    private void OpenFolder() => Process.Start("explorer.exe", SelectedApplication!.InstallLocation!);

    private bool CanOpenFolder() => Directory.Exists(SelectedApplication?.InstallLocation);

    [RelayCommand]
    private void CloseDetails() => SelectedApplication = null;

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        Applications.Clear();
        var search = SearchText.ToLower();

        foreach (var application in _allApplications)
        {
            var name = application.Name.ToLower();
            var publisher = (application.Publisher ?? "").ToLower();

            if (name.Contains(search) || publisher.Contains(search))
            {
                Applications.Add(application);
            }
        }

        Status = $"{Applications.Count} programs";
    }
}
