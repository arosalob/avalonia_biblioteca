using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Proyecto.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private string saludo = "Hola Mundo";

    [RelayCommand]
    private void MiComando()
    {
        Saludo = "¡Botón pulsado!";
    }
}
