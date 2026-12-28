using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PideYa.Application.Interfaces;
using PideYa.Domain.Enums;
using PideYa.Web.Models;

namespace PideYa.Web.Controllers;

/// <summary>
/// Controlador MVC para armar pedidos (HU-01) y consultar pedidos del día (HU-05).
/// </summary>
public class PedidosController(IPedidoService pedidos, IMenuService menu) : Controller
{
    private const string CarnePorDefecto = "202100171";

    /// <summary>
    /// Obtiene el carné del estudiante autenticado o un carné simulado para pruebas sin login.
    /// </summary>
    private string ObtenerCarneActual() => User.Identity?.Name ?? CarnePorDefecto;

    private async Task CargarProductosAsync()
    {
        var activos = await menu.ActivosAsync();
        var items = activos.Select(p => new
        {
            p.Id,
            Etiqueta = $"{p.Nombre} (Q {p.Precio:N2})"
        });

        ViewBag.Productos = new SelectList(items, "Id", "Etiqueta");
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarProductosAsync();
        return View(new CrearPedidoVm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CrearPedidoVm vm)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductosAsync();
            return View(vm);
        }

        try
        {
            var pedido = await pedidos.CrearAsync(ObtenerCarneActual(), vm.ProductoId, vm.Cantidad);
            TempData["MensajeExito"] = $"Pedido #{pedido.Id} registrado correctamente.";
            return RedirectToAction(nameof(Detalle), new { id = pedido.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarProductosAsync();
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> MisPedidos()
    {
        var delDia = await pedidos.DelDiaAsync(ObtenerCarneActual());

        var items = delDia
            .OrderByDescending(p => p.Fecha)
            .ThenByDescending(p => p.Id)
            .Select(p => new MisPedidosItemVm
            {
                PedidoId = p.Id,
                Fecha = p.Fecha,
                Estado = p.Estado.ToString(),
                Total = p.Total(),
                PuedeRecoger = p.Estado == EstadoPedido.Listo
            })
            .ToList();

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await pedidos.BuscarAsync(id);
        if (pedido is null)
        {
            return NotFound();
        }

        var vm = new DetallePedidoVm
        {
            PedidoId = pedido.Id,
            Carne = pedido.Carne,
            Fecha = pedido.Fecha,
            Estado = pedido.Estado.ToString(),
            Total = pedido.Total(),
            Lineas = pedido.Lineas.Select(l => new DetalleLineaVm
            {
                ProductoNombre = l.Producto.Nombre,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.PrecioUnitario,
                Subtotal = l.Subtotal()
            }).ToList()
        };

        return View(vm);
    }
}
