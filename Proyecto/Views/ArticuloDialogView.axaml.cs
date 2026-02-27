using Avalonia.Controls;
using Avalonia.Interactivity;
using Proyecto.ViewModels;

namespace Proyecto.Views;

public partial class ArticuloDialogView : Window
{
    public ArticuloDialogView()
    {
        InitializeComponent();
    }

    private void OnGuardar(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ArticuloDialogViewModel vm) return;
        if (!vm.Validar()) return;

        try
        {
            var articulo = vm.ConstruirArticulo();
            Close(articulo);
        }
        catch (Exception ex)
        {
            vm.ErrorMensaje = ex.Message;
        }
    }

    private void OnCancelar(object? sender, RoutedEventArgs e) => Close(null);
}
