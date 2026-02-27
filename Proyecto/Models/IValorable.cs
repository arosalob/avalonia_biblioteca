namespace Proyecto.Models;

/// <summary>Contrato para artículos que admiten valoraciones.</summary>
public interface IValorable
{
    List<Valoracion> Valoraciones { get; }

    Valoracion AnadirValoracion(
        double  puntuacion,
        string? comentario   = null,
        string? palabrasClave= null,
        string  idUsuario    = "anonimo");

    double? MediaValoracion();
}
