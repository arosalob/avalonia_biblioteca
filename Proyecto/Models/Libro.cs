namespace Proyecto.Models;

/// <summary>Libro físico: prestable, valorable, con ISBN-10.</summary>
public class Libro : Articulo, IPrestable, IValorable
{
    // ------------------------------------------------------------------
    // Prestable
    // ------------------------------------------------------------------

    public bool Prestado { get; set; }

    public bool EstaDisponible() => !Prestado;

    public void Prestar()
    {
        if (Prestado)
            throw new InvalidOperationException("El libro ya está prestado.");
        Prestado = true;
    }

    public void Devolver()
    {
        if (!Prestado)
            throw new InvalidOperationException("El libro no estaba prestado.");
        Prestado = false;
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
    // Datos propios
    // ------------------------------------------------------------------

    public string Isbn { get; set; } = "";

    public override string Tipo         => "libro";
    public override string IsbnOFechas  => Isbn;
    public override string Estado       => Prestado ? "PRESTADO" : "Disponible";

    // ------------------------------------------------------------------
    // Constructor
    // ------------------------------------------------------------------

    public Libro() { }

    public Libro(string titulo, int anio, string fechaAdquisicion,
                 string isbn, bool prestado = false, int? id = null)
        : base(titulo, anio, fechaAdquisicion, id)
    {
        if (!ValidarIsbn(isbn))
            throw new ArgumentException($"ISBN-10 inválido: '{isbn}'.");
        Isbn    = isbn;
        Prestado= prestado;
    }

    // ------------------------------------------------------------------
    // Validación ISBN-10 (requerida por el enunciado)
    // ------------------------------------------------------------------

    /// <summary>
    /// Valida un ISBN-10: suma de dígitos ponderados (×10…×1) debe ser múltiplo de 11.
    /// </summary>
    /// <param name="isbn">Cadena de 10 dígitos (puede incluir guiones).</param>
    public static bool ValidarIsbn(string isbn)
    {
        isbn = isbn.Trim().Replace("-", "").Replace(" ", "");
        if (isbn.Length != 10 || !isbn.All(char.IsDigit))
            return false;
        int total = isbn.Select((c, i) => (c - '0') * (10 - i)).Sum();
        return total % 11 == 0;
    }
}
