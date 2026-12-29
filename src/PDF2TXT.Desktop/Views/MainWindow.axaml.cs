
using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using PDF2TXT.Desktop.ViewModels;

namespace PDF2TXT.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void SelectFiles_Click(
        object? sender,
        RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title = "Seleccionar inventarios PDF",
                    AllowMultiple = true,

                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("Documentos PDF")
                        {
                            Patterns = new[] { "*.pdf" },
                            MimeTypes = new[] { "application/pdf" }
                        }
                    }
                });

            var paths = files
                .Select(file => file.TryGetLocalPath())
                .OfType<string>()
                .ToArray();

            viewModel.AddFiles(paths);
        }
        catch (Exception ex)
        {
            viewModel.Summary =
                $"Error al seleccionar archivos: {ex.Message}";
        }
    }
}
