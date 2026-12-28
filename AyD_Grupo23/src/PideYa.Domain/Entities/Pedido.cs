using PideYa.Domain.Enums;

namespace PideYa.Domain.Entities;

/// <summary>
/// Entidad agregada que representa un pedido realizado por un estudiante.
/// </summary>
public class Pedido
{
    public int Id { get; set; }
    public string Carne { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Pendiente;
    public List<LineaPedido> Lineas { get; set; } = new();

    /// <summary>
    /// Constructor requerido por EF Core para materialización.
    /// </summary>
    protected Pedido() { }

    /// <summary>
    /// Crea un nuevo pedido asociado al carné del estudiante con la fecha actual.
    /// </summary>
    public Pedido(string carne)
    {
        if (string.IsNullOrWhiteSpace(carne))
        {
            throw new ArgumentException("El carné del estudiante es obligatorio.", nameof(carne));
        }

        Carne = carne.Trim();
        Fecha = DateTime.Now;
        Estado = EstadoPedido.Pendiente;
    }

    /// <summary>
    /// Calcula el monto total del pedido sumando los subtotales de todas sus líneas.
    /// </summary>
    public decimal Total() => Lineas.Sum(l => l.Subtotal());

    /// <summary>
    /// Agrega una línea al pedido validando que el producto esté activo y la cantidad esté entre 1 y 10.
    /// </summary>
    public void AgregarLinea(Producto producto, int cantidad)
    {
        ArgumentNullException.ThrowIfNull(producto);

        if (!producto.Activo)
        {
            throw new InvalidOperationException($"El producto '{producto.Nombre}' no está disponible actualmente.");
        }

        if (cantidad < 1 || cantidad > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe estar entre 1 y 10.");
        }

        Lineas.Add(new LineaPedido
        {
            ProductoId = producto.Id,
            Producto = producto,
            Cantidad = cantidad,
            PrecioUnitario = producto.Precio
        });
    }

    /// <summary>
    /// Marca el pedido como listo para recoger; requiere que el pedido esté pagado.
    /// </summary>
    public void MarcarListo()
    {
        if (Estado != EstadoPedido.Pagado)
        {
            throw new InvalidOperationException("Solo se puede marcar como listo un pedido en estado Pagado.");
        }

        Estado = EstadoPedido.Listo;
    }
}
