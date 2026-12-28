namespace PideYa.Web.Models;

/// <summary>
/// ViewModel de proyección para listar los pedidos del día del estudiante.
/// </summary>
public class MisPedidosItemVm
{
    public int PedidoId { get; set; }
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public bool PuedeRecoger { get; set; }
}
