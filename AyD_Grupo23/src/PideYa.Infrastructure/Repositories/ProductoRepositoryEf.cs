using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain.Entities;
using PideYa.Infrastructure.Persistence;

namespace PideYa.Infrastructure.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de productos.
/// </summary>
public class ProductoRepositoryEf(PideYaDb db) : IProductoRepository
{
    public Task<List<Producto>> ActivosAsync()
    {
        return db.Productos
            .AsNoTracking()
            .Where(p => p.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public Task<Producto?> BuscarPorIdAsync(int id)
    {
        return db.Productos.FirstOrDefaultAsync(p => p.Id == id);
    }
}
