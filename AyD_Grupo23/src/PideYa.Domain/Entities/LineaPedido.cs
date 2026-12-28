namespace PideYa.Domain.Entities;

/// <summary>
/// Representa una línea de detalle dentro de un pedido.
/// </summary>
public class LineaPedido
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Calcula el subtotal de la línea multiplicando la cantidad por el precio unitario.
    /// </summary>
    public decimal Subtotal() => Cantidad * PrecioUnitario;
}
