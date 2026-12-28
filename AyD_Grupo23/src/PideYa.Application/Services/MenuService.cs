using PideYa.Application.Interfaces;
using PideYa.Domain.Entities;

namespace PideYa.Application.Services;

/// <summary>
/// Servicio de aplicación para consultar los productos activos del menú.
/// </summary>
public class MenuService(IProductoRepository productos) : IMenuService
{
    public Task<List<Producto>> ActivosAsync()
    {
        return productos.ActivosAsync();
    }
}
