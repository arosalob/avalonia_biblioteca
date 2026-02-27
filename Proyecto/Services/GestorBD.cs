using Microsoft.Data.Sqlite;
using Proyecto.Models;

namespace Proyecto.Services;

/// <summary>
/// Gestiona todas las operaciones SQLite de la biblioteca.
/// Expone también las funciones requeridas por el enunciado:
/// <c>CrearConexionBd</c> y <c>InicializarBd</c>.
/// </summary>
public class GestorBD : IDisposable
{
    private readonly string _connectionString;

    // ------------------------------------------------------------------
    // Inicialización
    // ------------------------------------------------------------------

    public GestorBD(string rutaBD)
    {
        _connectionString = $"Data Source={rutaBD};Foreign Keys=True;";
        InicializarBd(CrearConexionBd(rutaBD));
    }

    /// <summary>Crea y retorna una conexión a la base de datos.</summary>
    public SqliteConnection CrearConexionBd(string ruta)
    {
        var conn = new SqliteConnection($"Data Source={ruta};Foreign Keys=True;");
        conn.Open();
        return conn;
    }

    /// <summary>Crea las tablas si no existen.</summary>
    public void InicializarBd(SqliteConnection conexion)
    {
        using (conexion)
        {
            using var cmd = conexion.CreateCommand();
            cmd.CommandText = @"
                PRAGMA foreign_keys = ON;

                CREATE TABLE IF NOT EXISTS articulos (
                    id                INTEGER PRIMARY KEY AUTOINCREMENT,
                    tipo              TEXT    NOT NULL,
                    titulo            TEXT    NOT NULL,
                    anio              INTEGER NOT NULL,
                    fecha_adquisicion TEXT    NOT NULL,
                    isbn              TEXT,
                    prestado          INTEGER DEFAULT 0,
                    fecha_inicio      TEXT,
                    fecha_fin         TEXT
                );

                CREATE TABLE IF NOT EXISTS valoraciones (
                    id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    articulo_id    INTEGER NOT NULL
                                    REFERENCES articulos(id) ON DELETE CASCADE,
                    nota           REAL    NOT NULL,
                    comentario     TEXT    DEFAULT '',
                    palabras_clave TEXT    DEFAULT '',
                    id_usuario     TEXT    NOT NULL
                );";
            cmd.ExecuteNonQuery();
        }
    }

    // ------------------------------------------------------------------
    // CRUD Artículos
    // ------------------------------------------------------------------

    public int InsertarArticulo(Articulo a)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();

        if (a is Libro l)
        {
            cmd.CommandText = @"
                INSERT INTO articulos (tipo, titulo, anio, fecha_adquisicion, isbn, prestado)
                VALUES ('libro', $titulo, $anio, $fa, $isbn, $prestado)";
            cmd.Parameters.AddWithValue("$titulo",   l.Titulo);
            cmd.Parameters.AddWithValue("$anio",     l.Anio);
            cmd.Parameters.AddWithValue("$fa",       l.FechaAdquisicion);
            cmd.Parameters.AddWithValue("$isbn",     l.Isbn);
            cmd.Parameters.AddWithValue("$prestado", l.Prestado ? 1 : 0);
        }
        else if (a is Audiolibro au)
        {
            cmd.CommandText = @"
                INSERT INTO articulos (tipo, titulo, anio, fecha_adquisicion, fecha_inicio, fecha_fin)
                VALUES ('audiolibro', $titulo, $anio, $fa, $fi, $ff)";
            cmd.Parameters.AddWithValue("$titulo", au.Titulo);
            cmd.Parameters.AddWithValue("$anio",   au.Anio);
            cmd.Parameters.AddWithValue("$fa",     au.FechaAdquisicion);
            cmd.Parameters.AddWithValue("$fi",     au.FechaInicio);
            cmd.Parameters.AddWithValue("$ff",     au.FechaFin);
        }
        else throw new ArgumentException("Tipo de artículo desconocido.");

        cmd.ExecuteNonQuery();

        using var cmdId = conn.CreateCommand();
        cmdId.CommandText = "SELECT last_insert_rowid()";
        long id = (long)(cmdId.ExecuteScalar() ?? throw new InvalidOperationException("No se pudo obtener el ID del artículo insertado."));
        a.Id = (int)id;
        return (int)id;
    }

    public void ActualizarArticulo(Articulo a)
    {
        if (a.Id is null) throw new ArgumentException("El artículo no tiene Id.");
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();

        if (a is Libro l)
        {
            cmd.CommandText = @"
                UPDATE articulos SET titulo=$titulo, anio=$anio,
                    fecha_adquisicion=$fa, isbn=$isbn, prestado=$prestado
                WHERE id=$id";
            cmd.Parameters.AddWithValue("$titulo",   l.Titulo);
            cmd.Parameters.AddWithValue("$anio",     l.Anio);
            cmd.Parameters.AddWithValue("$fa",       l.FechaAdquisicion);
            cmd.Parameters.AddWithValue("$isbn",     l.Isbn);
            cmd.Parameters.AddWithValue("$prestado", l.Prestado ? 1 : 0);
            cmd.Parameters.AddWithValue("$id",       l.Id);
        }
        else if (a is Audiolibro au)
        {
            cmd.CommandText = @"
                UPDATE articulos SET titulo=$titulo, anio=$anio,
                    fecha_adquisicion=$fa, fecha_inicio=$fi, fecha_fin=$ff
                WHERE id=$id";
            cmd.Parameters.AddWithValue("$titulo", au.Titulo);
            cmd.Parameters.AddWithValue("$anio",   au.Anio);
            cmd.Parameters.AddWithValue("$fa",     au.FechaAdquisicion);
            cmd.Parameters.AddWithValue("$fi",     au.FechaInicio);
            cmd.Parameters.AddWithValue("$ff",     au.FechaFin);
            cmd.Parameters.AddWithValue("$id",     au.Id);
        }
        cmd.ExecuteNonQuery();
    }

    public void EliminarArticulo(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM articulos WHERE id=$id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Articulo> ObtenerTodos()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, AVG(v.nota) AS media
            FROM articulos a
            LEFT JOIN valoraciones v ON v.articulo_id = a.id
            GROUP BY a.id
            ORDER BY a.titulo";
        return LeerArticulos(cmd);
    }

    public Articulo? ObtenerPorId(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT a.*, AVG(v.nota) AS media
            FROM articulos a
            LEFT JOIN valoraciones v ON v.articulo_id = a.id
            WHERE a.id = $id
            GROUP BY a.id";
        cmd.Parameters.AddWithValue("$id", id);
        var lista = LeerArticulos(cmd);
        return lista.Count > 0 ? lista[0] : null;
    }

    /// <summary>
    /// Busca artículos con filtros opcionales.
    /// </summary>
    public List<Articulo> BuscarArticulos(
        string[] titulos,
        string?  tipo      = null,
        int?     anio      = null,
        string?  isbn      = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();

        var clausulas = new List<string>();
        int paramIdx  = 0;

        if (titulos.Length > 0)
        {
            var subCond = titulos.Select(t =>
            {
                var pname = $"$titulo{paramIdx++}";
                cmd.Parameters.AddWithValue(pname, $"%{t.ToLower()}%");
                return $"LOWER(a.titulo) LIKE {pname}";
            });
            clausulas.Add($"({string.Join(" OR ", subCond)})");
        }

        if (tipo != null)
        {
            cmd.Parameters.AddWithValue("$tipo", tipo.ToLower());
            clausulas.Add("a.tipo = $tipo");
        }
        if (anio != null)
        {
            cmd.Parameters.AddWithValue("$anio", anio.Value);
            clausulas.Add("a.anio = $anio");
        }
        if (isbn != null)
        {
            cmd.Parameters.AddWithValue("$isbn", isbn);
            clausulas.Add("a.isbn = $isbn");
        }

        var where = clausulas.Count > 0 ? "WHERE " + string.Join(" AND ", clausulas) : "";
        cmd.CommandText = $@"
            SELECT a.*, AVG(v.nota) AS media
            FROM articulos a
            LEFT JOIN valoraciones v ON v.articulo_id = a.id
            {where}
            GROUP BY a.id
            ORDER BY a.titulo";

        return LeerArticulos(cmd);
    }

    // ------------------------------------------------------------------
    // Valoraciones
    // ------------------------------------------------------------------

    public int InsertarValoracion(int articuloId, Valoracion v)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO valoraciones (articulo_id, nota, comentario, palabras_clave, id_usuario)
            VALUES ($aid, $nota, $com, $pk, $user);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$aid",  articuloId);
        cmd.Parameters.AddWithValue("$nota", v.Nota);
        cmd.Parameters.AddWithValue("$com",  v.Comentario);
        cmd.Parameters.AddWithValue("$pk",   v.PalabrasClave);
        cmd.Parameters.AddWithValue("$user", v.IdUsuario);
        return (int)(long)(cmd.ExecuteScalar() ?? 0);
    }

    public List<Valoracion> ObtenerValoraciones(int articuloId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT id, nota, comentario, palabras_clave, id_usuario
            FROM valoraciones WHERE articulo_id=$aid ORDER BY id";
        cmd.Parameters.AddWithValue("$aid", articuloId);

        var result = new List<Valoracion>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var val = new Valoracion(
                reader.GetDouble(1),
                reader.GetString(4),
                reader.IsDBNull(2) ? "" : reader.GetString(2),
                reader.IsDBNull(3) ? "" : reader.GetString(3))
            {
                Id = reader.GetInt32(0),
                ArticuloId = articuloId
            };
            result.Add(val);
        }
        return result;
    }

    public double? MediaValoracion(int articuloId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT AVG(nota) FROM valoraciones WHERE articulo_id=$aid";
        cmd.Parameters.AddWithValue("$aid", articuloId);
        var val = cmd.ExecuteScalar();
        return val is DBNull or null ? null : Math.Round(Convert.ToDouble(val), 2);
    }

    // ------------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------------

    private static List<Articulo> LeerArticulos(SqliteCommand cmd)
    {
        var lista = new List<Articulo>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            string tipo = reader.GetString(reader.GetOrdinal("tipo"));
            Articulo a;

            if (tipo == "libro")
            {
                a = new Libro(
                    titulo:           reader.GetString(reader.GetOrdinal("titulo")),
                    anio:             reader.GetInt32(reader.GetOrdinal("anio")),
                    fechaAdquisicion: reader.GetString(reader.GetOrdinal("fecha_adquisicion")),
                    isbn:             reader.IsDBNull(reader.GetOrdinal("isbn")) ? "0000000000" : reader.GetString(reader.GetOrdinal("isbn")),
                    prestado:         reader.GetInt32(reader.GetOrdinal("prestado")) == 1,
                    id:               reader.GetInt32(reader.GetOrdinal("id")));
            }
            else
            {
                a = new Audiolibro(
                    titulo:           reader.GetString(reader.GetOrdinal("titulo")),
                    anio:             reader.GetInt32(reader.GetOrdinal("anio")),
                    fechaAdquisicion: reader.GetString(reader.GetOrdinal("fecha_adquisicion")),
                    fechaInicio:      reader.IsDBNull(reader.GetOrdinal("fecha_inicio")) ? "" : reader.GetString(reader.GetOrdinal("fecha_inicio")),
                    fechaFin:         reader.IsDBNull(reader.GetOrdinal("fecha_fin"))    ? "" : reader.GetString(reader.GetOrdinal("fecha_fin")),
                    id:               reader.GetInt32(reader.GetOrdinal("id")));
            }

            int mediaOrd = reader.GetOrdinal("media");
            a.MediaDisplay = reader.IsDBNull(mediaOrd) ? null : Math.Round(reader.GetDouble(mediaOrd), 2);

            lista.Add(a);
        }
        return lista;
    }

    public void Dispose() { }
}
