using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto.Models;
using Proyecto.Services;

namespace Proyecto.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly BibliotecaService _service;
    private readonly IDialogService    _dialogs;

    // ------------------------------------------------------------------
    // Propiedades observables
    // ------------------------------------------------------------------

    [ObservableProperty]
    private ObservableCollection<Articulo> _articulos = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(
        nameof(EditarArticuloCommand),
        nameof(EliminarArticuloCommand),
        nameof(PrestarCommand),
        nameof(DevolverCommand),
        nameof(ValorarCommand),
        nameof(VerValoracionesCommand))]
    private Articulo? _articuloSeleccionado;

    [ObservableProperty] private string _textoBusqueda = "";
    [ObservableProperty] private string _tipoFiltro    = "todos";
    [ObservableProperty] private string _mensajeEstado = "Bienvenido a la Biblioteca.";

    // ------------------------------------------------------------------
    // Constructor
    // ------------------------------------------------------------------

    public MainWindowViewModel(BibliotecaService service, IDialogService dialogs)
    {
        _service = service;
        _dialogs = dialogs;
        CargarCatalogo();
    }

    // ------------------------------------------------------------------
    // Carga y filtrado
    // ------------------------------------------------------------------

    private void CargarCatalogo(List<Articulo>? articulos = null)
    {
        var lista = articulos ?? _service.ObtenerTodos();
        Articulos = new ObservableCollection<Articulo>(lista);
        MensajeEstado = $"{Articulos.Count} artículo(s) en catálogo.";
    }

    /// <summary>Recarga el catálogo completo desde la BD (llamado al cargar la vista).</summary>
    public void RecargarCatalogo() => CargarCatalogo();

    partial void OnTextoBusquedaChanged(string value) => FiltrarEnTiempoReal();
    partial void OnTipoFiltroChanged(string value)    => FiltrarEnTiempoReal();

    private void FiltrarEnTiempoReal()
    {
        string[] titulos = string.IsNullOrWhiteSpace(TextoBusqueda)
            ? [] : [TextoBusqueda];
        string? tipo = TipoFiltro == "todos" ? null : TipoFiltro;
        CargarCatalogo(_service.BuscarItems(titulos, tipo: tipo));
    }

    // ------------------------------------------------------------------
    // CanExecute helpers
    // ------------------------------------------------------------------

    private bool HaySeleccionado() => ArticuloSeleccionado is not null;

    // ------------------------------------------------------------------
    // Comandos CRUD
    // ------------------------------------------------------------------

    [RelayCommand]
    private async Task NuevoArticuloAsync()
    {
        try
        {
            var resultado = await _dialogs.ShowArticuloDialogAsync();
            if (resultado is null) return;
            _service.InsertarArticulo(resultado);
            CargarCatalogo();
            MensajeEstado = $"Artículo '{resultado.Titulo}' creado.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task EditarArticuloAsync()
    {
        if (ArticuloSeleccionado is null) return;
        try
        {
            var resultado = await _dialogs.ShowArticuloDialogAsync(ArticuloSeleccionado);
            if (resultado is null) return;
            _service.ActualizarArticulo(resultado);
            CargarCatalogo();
            MensajeEstado = $"Artículo '{resultado.Titulo}' actualizado.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task EliminarArticuloAsync()
    {
        if (ArticuloSeleccionado is null) return;
        try
        {
            bool confirmar = await _dialogs.ShowConfirmAsync(
                $"¿Eliminar '{ArticuloSeleccionado.Titulo}'?\nTambién se borrarán sus valoraciones.");
            if (!confirmar) return;
            _service.EliminarArticulo(ArticuloSeleccionado.Id!.Value);
            CargarCatalogo();
            MensajeEstado = "Artículo eliminado.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    // ------------------------------------------------------------------
    // Préstamos
    // ------------------------------------------------------------------

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task PrestarAsync()
    {
        if (ArticuloSeleccionado is null) return;
        var titulo = ArticuloSeleccionado.Titulo;
        var id     = ArticuloSeleccionado.Id!.Value;
        try
        {
            _service.PrestarLibro(id);
            CargarCatalogo();
            MensajeEstado = $"Libro '{titulo}' prestado.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task DevolverAsync()
    {
        if (ArticuloSeleccionado is null) return;
        var titulo = ArticuloSeleccionado.Titulo;
        var id     = ArticuloSeleccionado.Id!.Value;
        try
        {
            _service.DevolverLibro(id);
            CargarCatalogo();
            MensajeEstado = $"Libro '{titulo}' devuelto.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    // ------------------------------------------------------------------
    // Valoraciones
    // ------------------------------------------------------------------

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task ValorarAsync()
    {
        if (ArticuloSeleccionado is null) return;
        var titulo = ArticuloSeleccionado.Titulo;
        var id     = ArticuloSeleccionado.Id!.Value;
        try
        {
            var valoracion = await _dialogs.ShowValorarDialogAsync(titulo);
            if (valoracion is null) return;
            _service.AnadirValoracion(id,
                valoracion.Nota, valoracion.Comentario,
                valoracion.PalabrasClave, valoracion.IdUsuario);
            CargarCatalogo();
            MensajeEstado = $"Valoración añadida a '{titulo}'.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand(CanExecute = nameof(HaySeleccionado))]
    private async Task VerValoracionesAsync()
    {
        if (ArticuloSeleccionado is null) return;
        try
        {
            var vals  = _service.ObtenerValoraciones(ArticuloSeleccionado.Id!.Value);
            var media = _service.MediaValoracion(ArticuloSeleccionado.Id!.Value);
            await _dialogs.ShowValoracionesDialogAsync(vals, ArticuloSeleccionado.Titulo, media);
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    // ------------------------------------------------------------------
    // CSV
    // ------------------------------------------------------------------

    // ------------------------------------------------------------------
    // Búsqueda avanzada
    // ------------------------------------------------------------------

    [RelayCommand]
    private async Task BusquedaAvanzadaAsync()
    {
        try
        {
            var p = await _dialogs.ShowBusquedaAvanzadaAsync();
            if (p is null) return;
            var resultados = _service.BuscarItems(p.Titulos, p.Tipo, p.Anio, p.Disponible, p.Isbn);
            CargarCatalogo(resultados);
            MensajeEstado = $"{resultados.Count} resultado(s) encontrado(s). (Borra el buscador para ver todo)";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand]
    private async Task ExportarCsvAsync()
    {
        try
        {
            var ruta = await _dialogs.ShowSaveFilePickerAsync("Exportar catálogo", "catalogo.csv");
            if (ruta is null) return;
            _service.ExportarCsv(ruta);
            await _dialogs.ShowInfoAsync($"Catálogo exportado a:\n{ruta}");
            MensajeEstado = $"Exportado a '{ruta}'.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }

    [RelayCommand]
    private async Task ImportarCsvAsync()
    {
        try
        {
            var ruta = await _dialogs.ShowOpenFilePickerAsync("Importar catálogo desde CSV");
            if (ruta is null) return;
            int n = _service.ImportarCsv(ruta);
            await _dialogs.ShowInfoAsync($"Se importaron {n} artículo(s).");
            CargarCatalogo();
            MensajeEstado = $"Importados {n} artículo(s) desde CSV.";
        }
        catch (Exception ex) { await _dialogs.ShowErrorAsync(ex.Message); }
    }
}
