using Proyecto.Models;

namespace Proyecto.ViewModels;

/// <summary>ViewModel para la ventana de visualización de valoraciones.</summary>
public class ValoracionesViewModel : ViewModelBase
{
    public string             TituloArticulo { get; }
    public string             MediaStr       { get; }
    public List<Valoracion>   Valoraciones   { get; }

    public ValoracionesViewModel(
        IEnumerable<Valoracion> valoraciones,
        string titulo,
        double? media)
    {
        TituloArticulo = titulo;
        Valoraciones   = valoraciones.ToList();
        MediaStr       = media.HasValue ? $"{media.Value:F2}" : "Sin valoraciones";
    }
}
