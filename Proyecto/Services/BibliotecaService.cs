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

        // ── Libros (ISBN-10 matemáticamente válidos) ──────────────────
        var quijote = new Libro("El ingenioso hidalgo don quijote de la mancha",
            1605, "2020-01-15", "0306406152");
        _gestor.InsertarArticulo(quijote);
        _gestor.InsertarValoracion(quijote.Id!.Value, new Valoracion(9.5, "maria_g",
            "Una obra maestra de la literatura universal. Cervantes logra mezclar humor y melancolía de forma inigualable.",
            "clásico,humor,caballería"));
        _gestor.InsertarValoracion(quijote.Id!.Value, new Valoracion(8.0, "david_r",
            "Lectura densa pero gratificante. Requiere paciencia, especialmente en la primera parte.",
            "clásico,filosofía"));
        _gestor.InsertarValoracion(quijote.Id!.Value, new Valoracion(10.0, "lucia_m",
            "El mejor libro jamás escrito en castellano. Cada relectura descubre nuevas capas de significado.",
            "clásico,imprescindible"));

        var soledad = new Libro("Cien años de soledad",
            1967, "2021-03-20", "0132350882");
        _gestor.InsertarArticulo(soledad);
        _gestor.InsertarValoracion(soledad.Id!.Value, new Valoracion(9.0, "ana_p",
            "El realismo mágico de García Márquez en su máxima expresión. La saga de los Buendía te atrapa desde la primera página.",
            "realismo mágico,Colombia,saga familiar"));
        _gestor.InsertarValoracion(soledad.Id!.Value, new Valoracion(7.5, "carlos_v",
            "Impresionante pero a veces confuso con tantos personajes con el mismo nombre. Recomendaría un árbol genealógico a mano.",
            "complejo,realismo mágico"));

        var cleanCode = new Libro("Clean code",
            2008, "2022-05-10", "0471958697");
        _gestor.InsertarArticulo(cleanCode);
        _gestor.InsertarValoracion(cleanCode.Id!.Value, new Valoracion(9.0, "jorge_s",
            "Lectura obligatoria para cualquier desarrollador. Los ejemplos en Java son claros y los principios son universales.",
            "programación,buenas prácticas,Java"));
        _gestor.InsertarValoracion(cleanCode.Id!.Value, new Valoracion(8.5, "elena_t",
            "Cambió completamente mi forma de escribir código. Los capítulos sobre nombres y funciones son especialmente valiosos.",
            "programación,refactoring"));
        _gestor.InsertarValoracion(cleanCode.Id!.Value, new Valoracion(7.0, "miguel_f",
            "Buen libro aunque algunos consejos han quedado algo desfasados con los lenguajes modernos.",
            "programación,clásico técnico"));

        var pragmatic = new Libro("The pragmatic programmer",
            1999, "2022-06-01", "0201379511");
        _gestor.InsertarArticulo(pragmatic);
        _gestor.InsertarValoracion(pragmatic.Id!.Value, new Valoracion(9.5, "sofia_n",
            "Uno de los libros más influyentes de la ingeniería del software. Consejos prácticos que siguen vigentes décadas después.",
            "programación,ingeniería,productividad"));
        _gestor.InsertarValoracion(pragmatic.Id!.Value, new Valoracion(8.0, "pedro_l",
            "Muy recomendable para desarrolladores con experiencia. Puede resultar abrumador para principiantes.",
            "programación,buenas prácticas"));

        var rosa = new Libro("El nombre de la rosa",
            1980, "2023-01-10", "0452011876");
        _gestor.InsertarArticulo(rosa);
        _gestor.InsertarValoracion(rosa.Id!.Value, new Valoracion(8.5, "irene_c",
            "Una novela que mezcla misterio medieval, filosofía y semiótica de manera magistral. Umberto Eco en estado puro.",
            "misterio,medieval,filosofía"));
        _gestor.InsertarValoracion(rosa.Id!.Value, new Valoracion(9.0, "roberto_m",
            "Fascinante. El trasfondo histórico es meticuloso y la trama del asesinato en la abadía mantiene la tensión hasta el final.",
            "misterio,historia,Italia"));
        _gestor.InsertarValoracion(rosa.Id!.Value, new Valoracion(6.5, "paula_h",
            "Interesante pero los largos pasajes en latín sin traducción pueden resultar frustrantes.",
            "complejo,académico"));

        // ── Audiolibros ───────────────────────────────────────────────
        var potter = new Audiolibro("Harry potter y la piedra filosofal",
            2000, "2021-01-01", "2025-01-01", "2027-12-31");
        _gestor.InsertarArticulo(potter);
        _gestor.InsertarValoracion(potter.Id!.Value, new Valoracion(9.5, "nuria_v",
            "La narración es excelente y da vida a todos los personajes. Perfecta para escuchar en el coche o durante el ejercicio.",
            "fantasía,audiolibro,juvenil"));
        _gestor.InsertarValoracion(potter.Id!.Value, new Valoracion(10.0, "tomas_q",
            "El narrador hace un trabajo increíble diferenciando las voces. Una experiencia mágica.",
            "fantasía,imprescindible,magia"));
        _gestor.InsertarValoracion(potter.Id!.Value, new Valoracion(8.0, "alba_r",
            "Muy buena producción. Aunque ya conocía la historia, disfruté mucho de escucharla.",
            "fantasía,audiolibro"));

        var anillos = new Audiolibro("El señor de los anillos",
            2001, "2021-06-15", "2020-01-01", "2023-12-31");
        _gestor.InsertarArticulo(anillos);
        _gestor.InsertarValoracion(anillos.Id!.Value, new Valoracion(9.0, "hector_d",
            "La versión en audiolibro hace justicia a la épica de Tolkien. Escuchar las canciones élficas interpretadas es una experiencia única.",
            "fantasía épica,Tolkien,aventura"));
        _gestor.InsertarValoracion(anillos.Id!.Value, new Valoracion(8.5, "cristina_b",
            "Narración magistral. Algunos capítulos descriptivos son lentos pero la interpretación los hace llevaderos.",
            "fantasía épica,clásico"));

        var dune = new Audiolibro("Dune",
            1965, "2022-09-01", "2024-06-01", "2026-12-31");
        _gestor.InsertarArticulo(dune);
        _gestor.InsertarValoracion(dune.Id!.Value, new Valoracion(9.5, "victor_a",
            "Dune en audiolibro es una revelación. El elenco de voces da profundidad a un mundo increíblemente complejo.",
            "ciencia ficción,épico,política"));
        _gestor.InsertarValoracion(dune.Id!.Value, new Valoracion(8.0, "marta_e",
            "Excelente producción. La terminología del universo de Herbert puede ser difícil al principio pero merece la pena.",
            "ciencia ficción,worldbuilding"));
        _gestor.InsertarValoracion(dune.Id!.Value, new Valoracion(9.0, "andres_k",
            "Una de las mejores adaptaciones en audio de este clásico de la ciencia ficción. Completamente envolvente.",
            "ciencia ficción,clásico,aventura"));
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
