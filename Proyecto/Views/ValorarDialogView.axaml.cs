using Avalonia.Controls;
using Avalonia.Interactivity;
using Proyecto.ViewModels;

namespace Proyecto.Views;

public partial class ValorarDialogView : Window
{
    public ValorarDialogView()
    {
        InitializeComponent();
    }

    private void OnGuardar(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ValorarDialogViewModel vm) return;
        if (!vm.Validar()) return;

        try
        {
            var valoracion = vm.ConstruirValoracion();
            Close(valoracion);
        }
        catch (Exception ex)
        {
            vm.ErrorMensaje = ex.Message;
        }
    }

    private void OnCancelar(object? sender, RoutedEventArgs e) => Close(null);
}
