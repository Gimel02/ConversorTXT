
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PDF2TXT.Desktop.Models;

public partial class InventoryFileItem : ObservableObject
{
    public string FilePath { get; }

    public string FileName =>
        Path.GetFileName(FilePath);

    [ObservableProperty]
    private string? message;
    
    [ObservableProperty]
    private string folio = "—";

    [ObservableProperty]
    private int recordCount;

    [ObservableProperty]
    private string status = "Pendiente";

    [ObservableProperty]
    private string statusColor = "#94A3B8";

    public InventoryFileItem(string filePath)
    {
        FilePath = filePath;
    }
}
