namespace Proyecto.Models;

/// <summary>Valoración de un artículo valorable.</summary>
public class Valoracion
{
    public int    Id           { get; set; }
    public int    ArticuloId   { get; set; }
    public double Nota         { get; }
    public string Comentario   { get; }
    public string PalabrasClave{ get; }
    public string IdUsuario    { get; }

    public Valoracion(double nota, string idUsuario, string comentario = "", string palabrasClave = "")
    {
        if (nota < 0 || nota > 10)
            throw new ArgumentException("La nota debe estar comprendida entre 0 y 10.");
        if (string.IsNullOrWhiteSpace(idUsuario))
            throw new ArgumentException("El identificador de usuario es obligatorio.");

        Nota         = nota;
        IdUsuario    = idUsuario.Trim();
        Comentario   = comentario;
        PalabrasClave= palabrasClave;
    }
}
