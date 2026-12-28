using PideYa.Application.Interfaces;
using PideYa.Domain.Entities;

namespace PideYa.Application.Services;

/// <summary>
/// Servicio de aplicación que orquesta la creación y consulta de pedidos.
/// </summary>
public class PedidoService(IPedidoRepository pedidos, IProductoRepository productos) : IPedidoService
{
    public async Task<Pedido> CrearAsync(string carne, int productoId, int cantidad)
    {
        var producto = await productos.BuscarPorIdAsync(productoId)
            ?? throw new KeyNotFoundException($"No existe un producto con el identificador {productoId}.");

        var pedido = new Pedido(carne);
        pedido.AgregarLinea(producto, cantidad);

        await pedidos.AgregarAsync(pedido);
        await pedidos.GuardarAsync();

        return pedido;
    }

    public Task<List<Pedido>> DelDiaAsync(string carne)
    {
        return pedidos.DelDiaPorCarneAsync(carne, DateTime.Today);
    }

    public Task<Pedido?> BuscarAsync(int id)
    {
        return pedidos.BuscarAsync(id);
    }
}
