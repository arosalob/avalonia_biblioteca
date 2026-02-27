using Proyecto.Models;

namespace Proyecto.Services;

/// <summary>
/// Contrato para el servicio de diálogos.
/// Permite que los ViewModels muestren ventanas sin acoplarse a la capa de Vista.
/// </summary>
public interface IDialogService
{
    Task<Articulo?>          ShowArticuloDialogAsync(Articulo? existing = null);
    Task<Valoracion?>        ShowValorarDialogAsync(string tituloArticulo);
    Task<ParametrosBusqueda?> ShowBusquedaAvanzadaAsync();
    Task               ShowValoracionesDialogAsync(IEnumerable<Valoracion> valoraciones,
                                                   string titulo, double? media);
    Task<string?>      ShowSaveFilePickerAsync(string title, string defaultName);
    Task<string?>      ShowOpenFilePickerAsync(string title);
    Task               ShowErrorAsync(string message);
    Task               ShowInfoAsync(string message);
    Task<bool>         ShowConfirmAsync(string message);
}
