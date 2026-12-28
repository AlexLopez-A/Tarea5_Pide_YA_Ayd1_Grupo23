using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Domain.Entities;
using PideYa.Infrastructure.Persistence;

namespace PideYa.Infrastructure.Repositories;

/// <summary>
/// Implementación EF Core del repositorio de pedidos.
/// </summary>
public class PedidoRepositoryEf(PideYaDb db) : IPedidoRepository
{
    public Task<Pedido?> BuscarAsync(int id)
    {
        return db.Pedidos
            .Include(p => p.Lineas)
            .ThenInclude(l => l.Producto)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<List<Pedido>> DelDiaPorCarneAsync(string carne, DateTime fecha)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1);

        return db.Pedidos
            .AsNoTracking()
            .Include(p => p.Lineas)
            .ThenInclude(l => l.Producto)
            .Where(p => p.Carne == carne && p.Fecha >= inicio && p.Fecha < fin)
            .OrderByDescending(p => p.Fecha)
            .ThenByDescending(p => p.Id)
            .ToListAsync();
    }

    public async Task AgregarAsync(Pedido pedido)
    {
        await db.Pedidos.AddAsync(pedido);
    }

    public Task GuardarAsync()
    {
        return db.SaveChangesAsync();
    }
}
