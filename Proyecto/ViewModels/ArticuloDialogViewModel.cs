using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto.Models;

namespace Proyecto.ViewModels;

/// <summary>ViewModel para el diálogo de creación/edición de artículos.</summary>
public partial class ArticuloDialogViewModel : ViewModelBase
{
    private readonly int? _idExistente;

    // ------------------------------------------------------------------
    // Tipo (controla visibilidad de las secciones del formulario)
    // ------------------------------------------------------------------

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(EsLibro), nameof(EsAudiolibro))]
    private string _tipoSeleccionado = "libro";

    public bool EsLibro      => TipoSeleccionado == "libro";
    public bool EsAudiolibro => TipoSeleccionado == "audiolibro";

    [RelayCommand]
    private void SetTipo(string tipo) => TipoSeleccionado = tipo;

    // ------------------------------------------------------------------
    // Campos comunes
    // ------------------------------------------------------------------

    [ObservableProperty] private string _titulo           = "";
    [ObservableProperty] private string _anioStr          = DateTime.Now.Year.ToString();
    [ObservableProperty] private string _fechaAdquisicion = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");

    // Campos sólo para Libro
    [ObservableProperty] private string _isbn = "";

    // Campos sólo para Audiolibro
    [ObservableProperty] private string _fechaInicio = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
    [ObservableProperty] private string _fechaFin    = DateOnly.FromDateTime(DateTime.Today.AddYears(1)).ToString("yyyy-MM-dd");

    // Error de validación
    [ObservableProperty] private string _errorMensaje = "";

    // ------------------------------------------------------------------
    // Constructor
    // ------------------------------------------------------------------

    public ArticuloDialogViewModel(Articulo? existing = null)
    {
        _idExistente = existing?.Id;

        if (existing is Libro l)
        {
            TipoSeleccionado = "libro";
            Titulo           = l.Titulo;
            AnioStr          = l.Anio.ToString();
            FechaAdquisicion = l.FechaAdquisicion;
            Isbn             = l.Isbn;
        }
        else if (existing is Audiolibro au)
        {
            TipoSeleccionado = "audiolibro";
            Titulo           = au.Titulo;
            AnioStr          = au.Anio.ToString();
            FechaAdquisicion = au.FechaAdquisicion;
            FechaInicio      = au.FechaInicio;
            FechaFin         = au.FechaFin;
        }
    }

    // ------------------------------------------------------------------
    // Validación y construcción
    // ------------------------------------------------------------------

    public bool Validar()
    {
        ErrorMensaje = "";

        if (string.IsNullOrWhiteSpace(Titulo))
        { ErrorMensaje = "El título es obligatorio."; return false; }

        if (!int.TryParse(AnioStr.Trim(), out int anio))
        { ErrorMensaje = "El año debe ser un número entero."; return false; }

        int actual = DateTime.Now.Year;
        if (anio < Articulo.AnoMin || anio > actual)
        { ErrorMensaje = $"El año debe estar entre {Articulo.AnoMin} y {actual}."; return false; }

        if (TipoSeleccionado == "libro")
        {
            if (!Libro.ValidarIsbn(Isbn))
            { ErrorMensaje = $"ISBN-10 inválido: '{Isbn}'."; return false; }
        }

        return true;
    }

    /// <summary>Construye el artículo con los datos del formulario (llamar sólo tras Validar()).</summary>
    public Articulo ConstruirArticulo()
    {
        int anio = int.Parse(AnioStr.Trim());

        return TipoSeleccionado == "libro"
            ? new Libro(Titulo, anio, FechaAdquisicion, Isbn, false, _idExistente)
            : (Articulo)new Audiolibro(Titulo, anio, FechaAdquisicion, FechaInicio, FechaFin, _idExistente);
    }
}
