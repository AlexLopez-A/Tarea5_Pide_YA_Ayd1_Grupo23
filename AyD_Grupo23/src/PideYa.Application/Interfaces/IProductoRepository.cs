using PideYa.Domain.Entities;

namespace PideYa.Application.Interfaces;

/// <summary>
/// Contrato de acceso a datos para los productos del menú.
/// </summary>
public interface IProductoRepository
{
    Task<List<Producto>> ActivosAsync();
    Task<Producto?> BuscarPorIdAsync(int id);
}
