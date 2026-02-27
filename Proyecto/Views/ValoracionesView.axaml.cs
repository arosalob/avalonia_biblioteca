using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Proyecto.Views;

public partial class ValoracionesView : Window
{
    public ValoracionesView()
    {
        InitializeComponent();
    }

    private void OnCerrar(object? sender, RoutedEventArgs e) => Close();
}
