using Avalonia.Controls;
using Avalonia.Interactivity;
using Proyecto.ViewModels;

namespace Proyecto.Views;

public partial class BusquedaAvanzadaView : Window
{
    public BusquedaAvanzadaView()
    {
        InitializeComponent();
    }

    private void OnBuscar(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not BusquedaAvanzadaViewModel vm) return;
        Close(vm.ObtenerParametros());
    }

    private void OnLimpiar(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not BusquedaAvanzadaViewModel vm) return;
        vm.TextoTitulos = "";
        vm.Filtros.Clear();
    }

    private void OnCancelar(object? sender, RoutedEventArgs e) => Close(null);
}
