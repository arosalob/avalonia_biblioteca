using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Proyecto.Services;
using Proyecto.ViewModels;
using Proyecto.Views;

namespace Proyecto;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            string rutaBD  = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "biblioteca.db");

            var service    = new BibliotecaService(rutaBD);
            var dialogs    = new DialogService();
            var viewModel  = new MainWindowViewModel(service, dialogs);

            desktop.MainWindow = new MainWindowView
            {
                DataContext = viewModel,
            };

            desktop.Exit += (_, __) => service.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
