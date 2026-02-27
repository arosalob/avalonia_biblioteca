using Avalonia.Controls;
using Proyecto.ViewModels;

namespace Proyecto.Views;

public partial class MainWindowView : Window
{
    public MainWindowView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            if (DataContext is MainWindowViewModel vm)
                vm.RecargarCatalogo();
        };
    }
}
