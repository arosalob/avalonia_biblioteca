namespace Proyecto.Models;

/// <summary>Audiolibro digital: valorable, descargable, con ventana de disponibilidad.</summary>
public class Audiolibro : Articulo, IValorable
{
    // ------------------------------------------------------------------
    // Datos propios
    // ------------------------------------------------------------------

    public string FechaInicio { get; set; } = "";
    public string FechaFin    { get; set; } = "";

    public override string Tipo => "audiolibro";

    public override string IsbnOFechas => $"{FechaInicio} → {FechaFin}";

    public override string Estado =>
        EstaDisponible() ? "Disponible" : "No disponible";

    // ------------------------------------------------------------------
    // Disponibilidad
    // ------------------------------------------------------------------

    public bool EstaDisponible()
    {
        if (!DateOnly.TryParse(FechaInicio, out var inicio) ||
            !DateOnly.TryParse(FechaFin,    out var fin))
            return false;
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        return inicio <= hoy && hoy <= fin;
    }

    // ------------------------------------------------------------------
    // Valorable
    // ------------------------------------------------------------------

    private readonly List<Valoracion> _valoraciones = new();
    public List<Valoracion> Valoraciones => _valoraciones;

    public Valoracion AnadirValoracion(
        double  puntuacion,
        string? comentario    = null,
        string? palabrasClave = null,
        string  idUsuario     = "anonimo")
    {
        var v = new Valoracion(puntuacion, idUsuario, comentario ?? "", palabrasClave ?? "");
        _valoraciones.Add(v);
        return v;
    }

    public double? MediaValoracion() =>
        _valoraciones.Count == 0
            ? null
            : Math.Round(_valoraciones.Average(v => v.Nota), 2);

    // ------------------------------------------------------------------
    // Constructor
    // ------------------------------------------------------------------

    public Audiolibro() { }

    public Audiolibro(string titulo, int anio, string fechaAdquisicion,
                      string fechaInicio, string fechaFin, int? id = null)
        : base(titulo, anio, fechaAdquisicion, id)
    {
        FechaInicio = fechaInicio;
        FechaFin    = fechaFin;
    }
}
