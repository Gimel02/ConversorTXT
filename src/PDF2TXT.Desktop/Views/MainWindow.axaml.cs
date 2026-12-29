
using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using PDF2TXT.Desktop.ViewModels;
using Avalonia.Input;
using Avalonia.Media;

namespace PDF2TXT.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DropZone.AddHandler(
            DragDrop.DragOverEvent, OnDragOver);

        DropZone.AddHandler(
            DragDrop.DragLeaveEvent, OnDragLeave);

        DropZone.AddHandler(
            DragDrop.DropEvent, OnDrop);
    }


    private void OnDragOver(
        object? sender,
        DragEventArgs e)
    {
        if (DataContext is MainViewModel viewModel &&
            viewModel.IsBusy)
        {
            ResetDropZone();

            e.DragEffects = DragDropEffects.None;
            e.Handled = true;

            return;
        }
        bool hasFiles =
            e.DataTransfer.Contains(DataFormat.File);

        e.DragEffects = hasFiles
            ? DragDropEffects.Copy
            : DragDropEffects.None;

        if (hasFiles)
        {
            DropZone.Background =
                new SolidColorBrush(
                    Color.Parse("#1E3A5F"));

            DropZone.BorderBrush =
                new SolidColorBrush(
                    Color.Parse("#60A5FA"));
        }

        e.Handled = true;
    }

    private void OnDragLeave(
        object? sender,
        DragEventArgs e)
    {
        ResetDropZone();
    }

    private void OnDrop(
        object? sender,
        DragEventArgs e)
    {
        ResetDropZone();

        if (DataContext is not MainViewModel viewModel)
            return;

        try
        {
            var files = e.DataTransfer.TryGetFiles();

            if (files is null)
                return;

            var paths = files
                .Select(file => file.TryGetLocalPath())
                .OfType<string>()
                .ToArray();

            viewModel.AddFiles(paths);
        }
        catch (Exception ex)
        {
            viewModel.Summary =
                $"Error al recibir archivos: {ex.Message}";
        }

        e.Handled = true;
    }

    private void ResetDropZone()
    {
        DropZone.Background =
            new SolidColorBrush(
                Color.Parse("#172033"));

        DropZone.BorderBrush =
            new SolidColorBrush(
                Color.Parse("#475569"));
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
