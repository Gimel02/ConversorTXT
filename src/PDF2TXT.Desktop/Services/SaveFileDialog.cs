
using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace PDF2TXT.Desktop.Services;

public sealed class SaveFileDialog : ISaveFileDialog
{
    private readonly Window _window;

    public SaveFileDialog(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);

        _window = window;
    }

    public async Task<string?> SelectOutputPathAsync(
        string suggestedFileName)
    {
        if (!_window.StorageProvider.CanSave)
        {
            throw new InvalidOperationException(
                "El sistema no permite guardar archivos.");
        }

        var file = await _window.StorageProvider
            .SaveFilePickerAsync(
                new FilePickerSaveOptions
                {
                    Title = "Guardar inventario TXT",

                    SuggestedFileName = suggestedFileName,

                    DefaultExtension = "txt",

                    ShowOverwritePrompt = true,

                    FileTypeChoices = new[]
                    {
                        new FilePickerFileType(
                            "Archivo de texto TXT")
                        {
                            Patterns = new[] { "*.txt" },
                            MimeTypes = new[] { "text/plain" }
                        }
                    }
                });

        if (file is null)
            return null;

        using (file)
        {
            string path = file.TryGetLocalPath()
                ?? throw new IOException(
                    "No se pudo obtener una ruta local.");

            if (!string.Equals(
                Path.GetExtension(path),
                ".txt",
                StringComparison.OrdinalIgnoreCase))
            {
                path += ".txt";
            }

            return path;
        }
    }
}
