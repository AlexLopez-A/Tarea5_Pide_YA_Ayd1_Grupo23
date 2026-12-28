namespace PideYa.Domain.Entities;

/// <summary>
/// Representa un producto disponible en el menú de la cafetería.
/// </summary>
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}
