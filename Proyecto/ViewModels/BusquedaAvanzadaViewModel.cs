using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Proyecto.Models;

namespace Proyecto.ViewModels;

// ── Representa un filtro campo=valor ──────────────────────────────────────────
public partial class FiltroItem : ObservableObject
{
    /// <summary>Campos disponibles para filtrar.</summary>
    public static IReadOnlyList<string> CamposDisponibles { get; } =
        ["Tipo", "Año", "Disponible", "ISBN"];

    [ObservableProperty] private string _campo = "Tipo";
    [ObservableProperty] private string _valor = "";
}

// ── ViewModel del diálogo de búsqueda avanzada ────────────────────────────────
public partial class BusquedaAvanzadaViewModel : ViewModelBase
{
    // Títulos separados por coma o nueva línea
    [ObservableProperty] private string _textoTitulos = "";

    public ObservableCollection<FiltroItem> Filtros { get; } = [];

    // ------------------------------------------------------------------
    // Comandos
    // ------------------------------------------------------------------

    [RelayCommand]
    private void AgregarFiltro() => Filtros.Add(new FiltroItem());

    [RelayCommand]
    private void QuitarFiltro(FiltroItem filtro) => Filtros.Remove(filtro);

    // ------------------------------------------------------------------
    // Construcción del resultado
    // ------------------------------------------------------------------

    /// <summary>Convierte los campos del formulario en un <see cref="ParametrosBusqueda"/>.</summary>
    public ParametrosBusqueda ObtenerParametros()
    {
        var titulos = TextoTitulos
            .Split([',', '\n', '\r'],
                   StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToArray();

        string? tipo       = null;
        int?    anio       = null;
        bool?   disponible = null;
        string? isbn       = null;

        foreach (var f in Filtros)
        {
            var val = f.Valor.Trim();
            switch (f.Campo)
            {
                case "Tipo":
                    if (!string.IsNullOrWhiteSpace(val))
                        tipo = val.ToLower();
                    break;

                case "Año":
                    if (int.TryParse(val, out int a))
                        anio = a;
                    break;

                case "Disponible":
                    disponible = val.ToLower() is "true" or "1" or "sí" or "si" or "yes" or "s";
                    break;

                case "ISBN":
                    if (!string.IsNullOrWhiteSpace(val))
                        isbn = val;
                    break;
            }
        }

        return new ParametrosBusqueda(titulos, tipo, anio, disponible, isbn);
    }
}
