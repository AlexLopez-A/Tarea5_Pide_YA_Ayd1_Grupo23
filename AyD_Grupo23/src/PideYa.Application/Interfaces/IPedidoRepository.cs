using PideYa.Domain.Entities;

namespace PideYa.Application.Interfaces;

/// <summary>
/// Contrato de persistencia para los pedidos de los estudiantes.
/// </summary>
public interface IPedidoRepository
{
    Task<Pedido?> BuscarAsync(int id);
    Task<List<Pedido>> DelDiaPorCarneAsync(string carne, DateTime fecha);
    Task AgregarAsync(Pedido pedido);
    Task GuardarAsync();
}
