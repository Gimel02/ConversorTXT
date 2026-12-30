
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PDF2TXT.Desktop.Models;
using PDF2TXT.Application.Models;
using PDF2TXT.Application.Services;
using PDF2TXT.Infrastructure.Pdf;
using PDF2TXT.Application.Interfaces;
using PDF2TXT.Infrastructure.Export;
using PDF2TXT.Desktop.Services;

namespace PDF2TXT.Desktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly InventoryBatchProcessor _processor;

    private readonly IInventoryExporter _exporter;

    private readonly ISaveFileDialog? _saveFileDialog;

    public ObservableCollection<InventoryFileItem> Files
        { get; } = new();

    public BatchResult? CurrentBatch { get; private set; }

    public DateTimeOffset RequestTimestamp { get; private set; }

    [ObservableProperty]
    private int documentCount;

    [ObservableProperty]
    private int duplicateCount;

    [ObservableProperty]
    private int recordCount;

    [ObservableProperty]
    private string? exportedFilePath;

    [ObservableProperty]
    private bool hasExportedFile;

    [ObservableProperty]
    private bool hasFiles;

    [ObservableProperty]
    private bool isEmpty = true;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string summary = "0 folios únicos · 0 errores";

    [ObservableProperty]
    private string convertButtonText = "Convertir PDF a TXT";

    public bool CanModifyFiles => !IsBusy;

    public bool CanConvert => HasFiles && !IsBusy;

    public MainViewModel() : this(null)
    {
    }

    public MainViewModel(ISaveFileDialog? saveFileDialog)
    {
        _saveFileDialog = saveFileDialog;

        _exporter = new TxtInventoryExporter();

        _processor = new InventoryBatchProcessor(
            new InventoryPdfParser(),
            new DuplicateDetector());

        Files.CollectionChanged += (_, _) =>
        {
            DocumentCount = Files.Count;
            HasFiles = Files.Count > 0;
            IsEmpty = Files.Count == 0;

            ResetResults();
        };
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanModifyFiles));
        OnPropertyChanged(nameof(CanConvert));

        ClearFilesCommand.NotifyCanExecuteChanged();
        ConvertCommand.NotifyCanExecuteChanged();
    }

    partial void OnHasFilesChanged(bool value)
    {
        OnPropertyChanged(nameof(CanConvert));

        ClearFilesCommand.NotifyCanExecuteChanged();
        ConvertCommand.NotifyCanExecuteChanged();
    }

    public void AddFiles(IEnumerable<string> paths)
    {
        if (IsBusy)
            return;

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

    private void ResetResults()
    {
        CurrentBatch = null;

        ExportedFilePath = null;

        HasExportedFile = false;

        DuplicateCount = 0;
        RecordCount = 0;

        Summary = "0 folios únicos · 0 errores";

        foreach (var file in Files)
        {
            file.Folio = "—";
            file.RecordCount = 0;
            file.Status = "Pendiente";
            file.StatusColor = "#94A3B8";
            file.Message = null;
        }
    }

    private bool CanClearFiles()
    {
        return HasFiles && !IsBusy;
    }

    [RelayCommand(CanExecute = nameof(CanClearFiles))]
    private void ClearFiles()
    {
        Files.Clear();
    }

    private bool CanExecuteConversion()
    {
        return CanConvert;
    }

    [RelayCommand(CanExecute = nameof(CanExecuteConversion))]
    private async Task ConvertAsync()
    {
        if (!CanConvert)
            return;

        RequestTimestamp = DateTimeOffset.Now;

        IsBusy = true;

        try
        {
            ResetResults();

            ConvertButtonText = "Procesando documentos...";
            Summary = "Analizando archivos PDF...";

            var paths = Files
                .Select(file => file.FilePath)
                .ToArray();

            foreach (var file in Files)
            {
                file.Status = "Procesando";
                file.StatusColor = "#60A5FA";
            }

            var result = await Task.Run(
                () => _processor.Process(paths));

            var resultsByPath = result.FileResults
                .ToDictionary(
                    file => file.FilePath,
                    StringComparer.Ordinal);

            foreach (var file in Files)
            {
                if (!resultsByPath.TryGetValue(
                    file.FilePath,
                    out var fileResult))
                {
                    throw new InvalidDataException(
                        $"No se obtuvo resultado para {file.FileName}.");
                }

                file.Folio = fileResult.Folio ?? "—";
                file.RecordCount = fileResult.RecordCount;
                file.Message = fileResult.Message;

                switch (fileResult.Status)
                {
                    case InventoryFileStatus.Accepted:

                        file.Status = "Correcto";
                        file.StatusColor = "#4ADE80";

                        break;

                    case InventoryFileStatus.Duplicate:

                        file.Status = "Duplicado";
                        file.StatusColor = "#FBBF24";

                        break;

                    case InventoryFileStatus.Error:

                        file.Status = "Error";
                        file.StatusColor = "#F87171";

                        break;
                }
            }

            CurrentBatch = result;

            DuplicateCount = result.TotalDuplicates;
            RecordCount = result.TotalItems;

            Summary =
                $"{result.TotalDocuments} folios únicos · " +
                $"{result.TotalErrors} errores";

            
            if (!result.CanExport)
            {
                Summary += " · Exportación bloqueada";

                return;
            }

            if (_saveFileDialog is null)
            {
                Summary += " · Selector de guardado no disponible";

                return;
            }

            try
            {
                ConvertButtonText = "Seleccionando destino...";

                string suggestedName =
                    $"Inventario_{RequestTimestamp:yyyyMMdd_HHmmss}.txt";

                string? outputPath =
                    await _saveFileDialog.SelectOutputPathAsync(
                        suggestedName);

                if (outputPath is null)
                {
                    Summary += " · Guardado cancelado";

                    return;
                }

                ConvertButtonText = "Guardando archivo TXT...";

                var timestamp = RequestTimestamp;

                await Task.Run(() =>
                    _exporter.Export(
                        result,
                        outputPath,
                        timestamp));

                ExportedFilePath = outputPath;

                HasExportedFile = true;

                Summary += " · TXT generado correctamente";
            }
            catch (Exception ex)
            {
                ExportedFilePath = null;

                HasExportedFile = false;

                Summary += $" · Error al guardar: {ex.Message}";
            }

        }
        catch (Exception ex)
        {
            ResetResults();

            Summary = $"Error de procesamiento: {ex.Message}";
        }
        finally
        {
            ConvertButtonText = "Convertir PDF a TXT";

            IsBusy = false;
        }
    }
}
