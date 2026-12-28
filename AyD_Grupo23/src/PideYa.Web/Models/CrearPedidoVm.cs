using System.ComponentModel.DataAnnotations;

namespace PideYa.Web.Models;

/// <summary>
/// InputModel para crear un nuevo pedido evitando overposting.
/// </summary>
public class CrearPedidoVm
{
    [Required(ErrorMessage = "Selecciona un producto.")]
    [Display(Name = "Producto")]
    public int ProductoId { get; set; }

    [Range(1, 10, ErrorMessage = "La cantidad debe estar entre 1 y 10")]
    [Display(Name = "Cantidad")]
    public int Cantidad { get; set; } = 1;
}
