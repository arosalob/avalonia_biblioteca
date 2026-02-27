using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Proyecto.Models;
using Proyecto.ViewModels;
using Proyecto.Views;

namespace Proyecto.Services;

/// <summary>
/// Implementación de <see cref="IDialogService"/> que crea ventanas Avalonia.
/// </summary>
public class DialogService : IDialogService
{
    // ------------------------------------------------------------------
    // Obtener la ventana principal (owner) en tiempo de ejecución
    // ------------------------------------------------------------------

    private static Window GetOwner() =>
        (Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)
            ?.MainWindow
        ?? throw new InvalidOperationException("No se encontró la ventana principal.");

    // ------------------------------------------------------------------
    // Búsqueda avanzada
    // ------------------------------------------------------------------

    public async Task<ParametrosBusqueda?> ShowBusquedaAvanzadaAsync()
    {
        var vm  = new BusquedaAvanzadaViewModel();
        var dlg = new BusquedaAvanzadaView { DataContext = vm };
        return await dlg.ShowDialog<ParametrosBusqueda?>(GetOwner());
    }

    // ------------------------------------------------------------------
    // Diálogos de artículo
    // ------------------------------------------------------------------

    public async Task<Articulo?> ShowArticuloDialogAsync(Articulo? existing = null)
    {
        var vm  = new ArticuloDialogViewModel(existing);
        var dlg = new ArticuloDialogView { DataContext = vm };
        return await dlg.ShowDialog<Articulo?>(GetOwner());
    }

    // ------------------------------------------------------------------
    // Valoraciones
    // ------------------------------------------------------------------

    public async Task<Valoracion?> ShowValorarDialogAsync(string tituloArticulo)
    {
        var vm  = new ValorarDialogViewModel(tituloArticulo);
        var dlg = new ValorarDialogView { DataContext = vm };
        return await dlg.ShowDialog<Valoracion?>(GetOwner());
    }

    public async Task ShowValoracionesDialogAsync(
        IEnumerable<Valoracion> valoraciones, string titulo, double? media)
    {
        var vm  = new ValoracionesViewModel(valoraciones, titulo, media);
        var dlg = new ValoracionesView { DataContext = vm };
        await dlg.ShowDialog(GetOwner());
    }

    // ------------------------------------------------------------------
    // Selectores de archivo
    // ------------------------------------------------------------------

    public async Task<string?> ShowSaveFilePickerAsync(string title, string defaultName)
    {
        var topLevel = TopLevel.GetTopLevel(GetOwner())!;
        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title                = title,
            SuggestedFileName    = defaultName,
            FileTypeChoices      = [new FilePickerFileType("CSV") { Patterns = ["*.csv"] }],
            DefaultExtension     = "csv",
        });
        return file?.Path.LocalPath;
    }

    public async Task<string?> ShowOpenFilePickerAsync(string title)
    {
        var topLevel = TopLevel.GetTopLevel(GetOwner())!;
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title       = title,
            AllowMultiple = false,
            FileTypeFilter = [new FilePickerFileType("CSV") { Patterns = ["*.csv"] }],
        });
        return files.Count > 0 ? files[0].Path.LocalPath : null;
    }

    // ------------------------------------------------------------------
    // Cuadros de mensaje
    // ------------------------------------------------------------------

    public Task ShowErrorAsync(string message)  => SimpleMessageBox.Show(GetOwner(), "Error",       message);
    public Task ShowInfoAsync(string message)   => SimpleMessageBox.Show(GetOwner(), "Información",  message);
    public Task<bool> ShowConfirmAsync(string message) =>
        SimpleMessageBox.ShowConfirm(GetOwner(), "Confirmar", message);
}
