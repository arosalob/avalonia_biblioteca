namespace Proyecto.Models;

/// <summary>Contrato para artículos prestables.</summary>
public interface IPrestable
{
    /// <summary>Número máximo de días de préstamo — compartido por todos los prestables.</summary>
    static int DiasMaxPrestamo { get; } = 31;

    bool Prestado { get; set; }
    bool EstaDisponible();
    void Prestar();
    void Devolver();
}
