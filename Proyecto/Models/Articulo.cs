namespace Proyecto.Models;

/// <summary>Clase abstracta base para todos los artículos de la biblioteca.</summary>
public abstract class Articulo
{
    public const int AnoMin = 1500;

    // ------------------------------------------------------------------
    // Propiedades de identidad y datos
    // ------------------------------------------------------------------

    public int? Id { get; set; }

    private string _titulo = "";
    public string Titulo
    {
        get => _titulo;
        set => _titulo = FormatearTitulo(value);
    }

    private int _anio;
    public int Anio
    {
        get => _anio;
        set
        {
            int anioActual = DateTime.Now.Year;
            if (value < AnoMin || value > anioActual)
                throw new ArgumentException(
                    $"El año debe estar comprendido entre {AnoMin} y {anioActual}.");
            _anio = value;
        }
    }

    public string FechaAdquisicion { get; set; } = "";

    /// <summary>Tipo textual del artículo ('libro' / 'audiolibro').</summary>
    public abstract string Tipo { get; }

    // ------------------------------------------------------------------
    // Propiedades de visualización (usadas por el DataGrid)
    // ------------------------------------------------------------------

    /// <summary>ISBN para libros; rango de fechas para audiolibros.</summary>
    public virtual string IsbnOFechas => "";

    /// <summary>Estado de préstamo / disponibilidad.</summary>
    public virtual string Estado => "";

    /// <summary>Media de valoraciones cargada desde la BD (nullable).</summary>
    public double? MediaDisplay { get; set; }

    /// <summary>Representación formateada de la media.</summary>
    public string MediaStr => MediaDisplay.HasValue ? $"{MediaDisplay.Value:F1}" : "—";

    // ------------------------------------------------------------------
    // Constructores
    // ------------------------------------------------------------------

    protected Articulo() { }

    protected Articulo(string titulo, int anio, string fechaAdquisicion, int? id = null)
    {
        Titulo          = titulo;
        Anio            = anio;
        FechaAdquisicion= fechaAdquisicion;
        Id              = id;
    }

    // ------------------------------------------------------------------
    // Utilidades estáticas requeridas por el enunciado
    // ------------------------------------------------------------------

    /// <summary>
    /// Formatea un título: primera letra en mayúsculas, resto en minúsculas,
    /// sin espacios al inicio/final.
    /// </summary>
    public static string FormatearTitulo(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            throw new ArgumentException("El título no puede estar vacío.");
        texto = texto.Trim();
        return char.ToUpper(texto[0]) + texto[1..].ToLower();
    }

    /// <summary>Valida un año y lo devuelve; lanza <see cref="ArgumentException"/> si no es válido.</summary>
    public static int ValidarAnio(int anio)
    {
        int actual = DateTime.Now.Year;
        if (anio < AnoMin || anio > actual)
            throw new ArgumentException($"El año debe estar entre {AnoMin} y {actual}.");
        return anio;
    }
}
