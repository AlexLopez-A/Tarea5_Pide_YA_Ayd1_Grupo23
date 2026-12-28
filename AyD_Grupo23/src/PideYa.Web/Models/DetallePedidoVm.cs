namespace PideYa.Web.Models;

/// <summary>
/// ViewModel para mostrar el resumen de un pedido específico.
/// </summary>
public class DetallePedidoVm
{
    public int PedidoId { get; set; }
    public string Carne { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<DetalleLineaVm> Lineas { get; set; } = new();
}

public class DetalleLineaVm
{
    public string ProductoNombre { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
