namespace Proyecto.Models;

/// <summary>DTO con los parámetros devueltos por el diálogo de búsqueda avanzada.</summary>
public record ParametrosBusqueda(
    string[] Titulos,
    string?  Tipo,
    int?     Anio,
    bool?    Disponible,
    string?  Isbn);
