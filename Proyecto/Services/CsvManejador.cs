using System.Globalization;
using Proyecto.Models;

namespace Proyecto.Services;

/// <summary>Exporta e importa artículos en formato CSV.</summary>
public static class CsvManejador
{
    private static readonly string[] Cabeceras =
    [
        "id", "tipo", "titulo", "anio", "fecha_adquisicion",
        "isbn", "prestado", "fecha_inicio", "fecha_fin", "media_valoracion"
    ];

    // ------------------------------------------------------------------
    // Exportar
    // ------------------------------------------------------------------

    public static void ExportarCsv(IEnumerable<Articulo> articulos, string ruta)
    {
        using var writer = new StreamWriter(ruta, append: false, System.Text.Encoding.UTF8);
        writer.WriteLine(string.Join(",", Cabeceras));

        foreach (var a in articulos)
        {
            string isbn      = a is Libro l  ? l.Isbn                  : "";
            string prestado  = a is Libro lp ? (lp.Prestado ? "1":"0") : "";
            string fechaIni  = a is Audiolibro au ? au.FechaInicio      : "";
            string fechaFin  = a is Audiolibro af ? af.FechaFin         : "";
            string media     = a.MediaDisplay.HasValue
                                   ? a.MediaDisplay.Value.ToString(CultureInfo.InvariantCulture)
                                   : "";

            writer.WriteLine(string.Join(",", EscapeCsv(a.Id?.ToString() ?? ""),
                EscapeCsv(a.Tipo), EscapeCsv(a.Titulo), a.Anio.ToString(),
                EscapeCsv(a.FechaAdquisicion), EscapeCsv(isbn), EscapeCsv(prestado),
                EscapeCsv(fechaIni), EscapeCsv(fechaFin), EscapeCsv(media)));
        }
    }

    // ------------------------------------------------------------------
    // Importar
    // ------------------------------------------------------------------

    public static List<Articulo> ImportarCsv(string ruta)
    {
        var result = new List<Articulo>();
        using var reader = new StreamReader(ruta, System.Text.Encoding.UTF8);

        string? headerLine = reader.ReadLine();
        if (headerLine is null) return result;

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                var cols = ParseCsvLine(line);
                if (cols.Length < 5) continue;

                string tipo             = cols[1].Trim().ToLower();
                string titulo           = cols[2].Trim();
                if (!int.TryParse(cols[3].Trim(), out int anio)) continue;
                string fechaAdquisicion = cols[4].Trim();

                Articulo a;
                if (tipo == "libro")
                {
                    string isbn     = cols.Length > 5 ? cols[5].Trim() : "";
                    bool   prestado = cols.Length > 6 && cols[6].Trim() == "1";
                    a = new Libro(titulo, anio, fechaAdquisicion, isbn, prestado);
                }
                else if (tipo == "audiolibro")
                {
                    string fechaIni = cols.Length > 7 ? cols[7].Trim() : "";
                    string fechaFin = cols.Length > 8 ? cols[8].Trim() : "";
                    a = new Audiolibro(titulo, anio, fechaAdquisicion, fechaIni, fechaFin);
                }
                else continue;

                result.Add(a);
            }
            catch { /* fila inválida: omitir y continuar */ }
        }
        return result;
    }

    // ------------------------------------------------------------------
    // Helpers CSV
    // ------------------------------------------------------------------

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";
        return value;
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        int i = 0;
        while (i < line.Length)
        {
            if (line[i] == '"')
            {
                i++;
                var sb = new System.Text.StringBuilder();
                while (i < line.Length)
                {
                    if (line[i] == '"' && i + 1 < line.Length && line[i + 1] == '"')
                    { sb.Append('"'); i += 2; }
                    else if (line[i] == '"') { i++; break; }
                    else { sb.Append(line[i++]); }
                }
                fields.Add(sb.ToString());
                if (i < line.Length && line[i] == ',') i++;
            }
            else
            {
                int start = i;
                while (i < line.Length && line[i] != ',') i++;
                fields.Add(line[start..i]);
                if (i < line.Length) i++;
            }
        }
        return [.. fields];
    }
}
