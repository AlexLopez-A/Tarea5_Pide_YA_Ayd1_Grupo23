using PideYa.Domain.Entities;

namespace PideYa.Application.Interfaces;

/// <summary>
/// Caso de uso de consulta del menú disponible.
/// </summary>
public interface IMenuService
{
    Task<List<Producto>> ActivosAsync();
}
