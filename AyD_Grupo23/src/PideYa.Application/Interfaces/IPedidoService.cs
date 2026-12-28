using PideYa.Domain.Entities;

namespace PideYa.Application.Interfaces;

/// <summary>
/// Casos de uso de aplicación para la gestión de pedidos.
/// </summary>
public interface IPedidoService
{
    Task<Pedido> CrearAsync(string carne, int productoId, int cantidad);
    Task<List<Pedido>> DelDiaAsync(string carne);
    Task<Pedido?> BuscarAsync(int id);
}
