using CommunityToolkit.Mvvm.ComponentModel;
using Proyecto.Models;

namespace Proyecto.ViewModels;

/// <summary>ViewModel para el diálogo de valoración de un artículo.</summary>
public partial class ValorarDialogViewModel : ViewModelBase
{
    public string TituloArticulo { get; }

    // ------------------------------------------------------------------
    // Campos del formulario
    // ------------------------------------------------------------------

    [ObservableProperty] private string _notaStr      = "5";
    [ObservableProperty] private string _idUsuario    = "";
    [ObservableProperty] private string _comentario   = "";
    [ObservableProperty] private string _palabrasClave= "";
    [ObservableProperty] private string _errorMensaje = "";

    public ValorarDialogViewModel(string tituloArticulo)
    {
        TituloArticulo = tituloArticulo;
    }

    // ------------------------------------------------------------------
    // Validación y construcción
    // ------------------------------------------------------------------

    public bool Validar()
    {
        ErrorMensaje = "";

        if (!double.TryParse(NotaStr.Trim().Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out double nota))
        { ErrorMensaje = "La nota debe ser un número."; return false; }

        if (nota < 0 || nota > 10)
        { ErrorMensaje = "La nota debe estar entre 0 y 10."; return false; }

        if (string.IsNullOrWhiteSpace(IdUsuario))
        { ErrorMensaje = "El identificador de usuario es obligatorio."; return false; }

        return true;
    }

    public Valoracion ConstruirValoracion()
    {
        double nota = double.Parse(NotaStr.Trim().Replace(',', '.'),
            System.Globalization.CultureInfo.InvariantCulture);
        return new Valoracion(nota, IdUsuario, Comentario, PalabrasClave);
    }
}
