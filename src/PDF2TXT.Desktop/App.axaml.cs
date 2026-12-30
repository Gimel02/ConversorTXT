
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PDF2TXT.Desktop.Services;
using PDF2TXT.Desktop.ViewModels;
using PDF2TXT.Desktop.Views;

namespace PDF2TXT.Desktop;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime
            is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();

            var saveFileDialog = new SaveFileDialog(window);

            window.DataContext =
                new MainViewModel(saveFileDialog);

            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
