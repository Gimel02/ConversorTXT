
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PDF2TXT.Desktop.Models;

namespace PDF2TXT.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<InventoryFileItem> Files
    { get; } = new();

    [ObservableProperty]
    private int documentCount;

    [ObservableProperty]
    private int duplicateCount;

    [ObservableProperty]
    private int recordCount;

    [ObservableProperty]
    private bool hasFiles;

    [ObservableProperty]
    private bool isEmpty = true;

    [ObservableProperty]
    private string summary = "0 folios únicos · 0 errores";

    public MainViewModel()
    {
        Files.CollectionChanged += (_, _) =>
        {
            DocumentCount = Files.Count;
            HasFiles = Files.Count > 0;
            IsEmpty = Files.Count == 0;
        };
    }

    public void AddFiles(IEnumerable<string> paths)
    {
        foreach (string path in paths)
        {
            if (string.IsNullOrWhiteSpace(path))
                continue;

            string fullPath = Path.GetFullPath(path);

            if (!File.Exists(fullPath))
                continue;

            if (!string.Equals(
                Path.GetExtension(fullPath),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
                continue;

            var comparer = OperatingSystem.IsWindows()
                ? StringComparer.OrdinalIgnoreCase
                : StringComparer.Ordinal;

            if (!Files.Any(file =>
                comparer.Equals(file.FilePath, fullPath)))
            {
                Files.Add(new InventoryFileItem(fullPath));
            }
        }
    }

    [RelayCommand]
    private void ClearFiles()
    {
        Files.Clear();

        DuplicateCount = 0;
        RecordCount = 0;
        Summary = "0 folios únicos · 0 errores";
    }
}
