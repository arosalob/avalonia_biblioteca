using Proyecto.Models;

namespace Proyecto.Services;

/// <summary>
/// Servicio de negocio que orquesta el acceso a datos (GestorBD + CsvManejador).
/// Equivale al controlador_biblioteca.py del enunciado.
/// </summary>
public class BibliotecaService : IDisposable
{
    private readonly GestorBD _gestor;

    public BibliotecaService(string rutaBD)
    {
        _gestor = new GestorBD(rutaBD);
        SembrarDatosIniciales();
    }

    /// <summary>Inserta artículos de ejemplo si la base de datos está vacía.</summary>
    private void SembrarDatosIniciales()
    {
        if (_gestor.ObtenerTodos().Count > 0) return;

        // Libros (ISBN-10 matemáticamente válidos)
        _gestor.InsertarArticulo(new Libro("El ingenioso hidalgo don quijote de la mancha",
            1605, "2020-01-15", "0306406152"));
        _gestor.InsertarArticulo(new Libro("Cien años de soledad",
            1967, "2021-03-20", "0132350882"));
        _gestor.InsertarArticulo(new Libro("Clean code",
            2008, "2022-05-10", "0471958697"));
        _gestor.InsertarArticulo(new Libro("The pragmatic programmer",
            1999, "2022-06-01", "0201379511"));
        _gestor.InsertarArticulo(new Libro("El nombre de la rosa",
            1980, "2023-01-10", "0452011876"));

        // Audiolibros  (con distintas ventanas de disponibilidad para mostrar variedad)
        _gestor.InsertarArticulo(new Audiolibro("Harry potter y la piedra filosofal",
            2000, "2021-01-01", "2025-01-01", "2027-12-31"));   // disponible ahora
        _gestor.InsertarArticulo(new Audiolibro("El señor de los anillos",
            2001, "2021-06-15", "2020-01-01", "2023-12-31"));   // no disponible (expirado)
        _gestor.InsertarArticulo(new Audiolibro("Dune",
            1965, "2022-09-01", "2024-06-01", "2026-12-31"));   // disponible ahora
    }

    // ------------------------------------------------------------------
    // CRUD Artículos
    // ------------------------------------------------------------------

    public Libro CrearLibro(string titulo, int anio, string fechaAdquisicion, string isbn)
    {
        var libro = new Libro(titulo, anio, fechaAdquisicion, isbn);
        _gestor.InsertarArticulo(libro);
        return libro;
    }

    public Audiolibro CrearAudiolibro(string titulo, int anio, string fechaAdquisicion,
                                      string fechaInicio, string fechaFin)
    {
        var audio = new Audiolibro(titulo, anio, fechaAdquisicion, fechaInicio, fechaFin);
        _gestor.InsertarArticulo(audio);
        return audio;
    }

    /// <summary>Persiste cualquier artículo ya construido (usado desde diálogos).</summary>
    public void InsertarArticulo(Articulo a) => _gestor.InsertarArticulo(a);

    public void ActualizarArticulo(Articulo a) => _gestor.ActualizarArticulo(a);

    public void EliminarArticulo(int id) => _gestor.EliminarArticulo(id);

    public List<Articulo> ObtenerTodos() => _gestor.ObtenerTodos();

    public Articulo? ObtenerPorId(int id) => _gestor.ObtenerPorId(id);

    // ------------------------------------------------------------------
    // Préstamos
    // ------------------------------------------------------------------

    public void PrestarLibro(int id)
    {
        var a = _gestor.ObtenerPorId(id)
            ?? throw new InvalidOperationException($"No existe artículo con id {id}.");
        if (a is not Libro libro)
            throw new InvalidOperationException("Sólo se pueden prestar libros.");
        libro.Prestar();
        _gestor.ActualizarArticulo(libro);
    }

    public void DevolverLibro(int id)
    {
        var a = _gestor.ObtenerPorId(id)
            ?? throw new InvalidOperationException($"No existe artículo con id {id}.");
        if (a is not Libro libro)
            throw new InvalidOperationException("Sólo se pueden devolver libros.");
        libro.Devolver();
        _gestor.ActualizarArticulo(libro);
    }

    // ------------------------------------------------------------------
    // Búsqueda  (función BuscarItems requerida por el enunciado)
    // ------------------------------------------------------------------

    /// <summary>
    /// Devuelve los artículos que cumplan las condiciones.
    /// </summary>
    /// <param name="titulos">Cero, uno o varios títulos (búsqueda parcial).</param>
    /// <param name="tipo">'libro', 'audiolibro' o null para todos.</param>
    /// <param name="anio">Año exacto o null.</param>
    /// <param name="disponible">Filtro de disponibilidad o null.</param>
    /// <param name="isbn">ISBN exacto o null.</param>
    public List<Articulo> BuscarItems(
        string[] titulos,
        string?  tipo      = null,
        int?     anio      = null,
        bool?    disponible = null,
        string?  isbn      = null)
    {
        var lista = _gestor.BuscarArticulos(titulos, tipo, anio, isbn);

        if (disponible.HasValue)
        {
            lista = lista.Where(a =>
            {
                bool disp = a is Libro l      ? l.EstaDisponible()
                          : a is Audiolibro au ? au.EstaDisponible()
                          : false;
                return disp == disponible.Value;
            }).ToList();
        }

        return lista;
    }

    // ------------------------------------------------------------------
    // Valoraciones  (función AnadirValoracion requerida por el enunciado)
    // ------------------------------------------------------------------

    /// <summary>
    /// Crea y persiste una valoración.
    /// </summary>
    /// <param name="articuloId">ID del artículo a valorar.</param>
    /// <param name="puntuacion">Nota obligatoria (0–10).</param>
    /// <param name="comentario">Comentario opcional.</param>
    /// <param name="palabrasClave">Palabras clave opcionales.</param>
    /// <param name="idUsuario">Identificador del usuario.</param>
    public Valoracion AnadirValoracion(
        int     articuloId,
        double  puntuacion,
        string? comentario    = null,
        string? palabrasClave = null,
        string  idUsuario     = "anonimo")
    {
        _ = _gestor.ObtenerPorId(articuloId)
            ?? throw new InvalidOperationException($"No existe artículo con id {articuloId}.");

        var v = new Valoracion(puntuacion, idUsuario, comentario ?? "", palabrasClave ?? "");
        _gestor.InsertarValoracion(articuloId, v);
        return v;
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId) =>
        _gestor.ObtenerValoraciones(articuloId);

    public double? MediaValoracion(int articuloId) =>
        _gestor.MediaValoracion(articuloId);

    // ------------------------------------------------------------------
    // CSV
    // ------------------------------------------------------------------

    public void ExportarCsv(string ruta)
    {
        var articulos = _gestor.ObtenerTodos();
        CsvManejador.ExportarCsv(articulos, ruta);
    }

    public int ImportarCsv(string ruta)
    {
        var articulos = CsvManejador.ImportarCsv(ruta);
        int count = 0;
        foreach (var a in articulos)
        {
            try { _gestor.InsertarArticulo(a); count++; }
            catch { /* fila inválida: ignorar */ }
        }
        return count;
    }

    // ------------------------------------------------------------------
    // Utilidades estáticas expuestas para la Vista
    // ------------------------------------------------------------------

    public static bool ValidarIsbn(string isbn)         => Libro.ValidarIsbn(isbn);
    public static string FormatearTitulo(string titulo) => Articulo.FormatearTitulo(titulo);

    public void Dispose() => _gestor.Dispose();
}
