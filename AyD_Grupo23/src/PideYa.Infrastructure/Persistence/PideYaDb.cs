using Microsoft.EntityFrameworkCore;
using PideYa.Domain.Entities;

namespace PideYa.Infrastructure.Persistence;

/// <summary>
/// Contexto de base de datos de Entity Framework Core para Mini PideYa.
/// </summary>
public class PideYaDb(DbContextOptions<PideYaDb> options) : DbContext(options)
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Precio).HasPrecision(10, 2);

            entity.HasData(
                new Producto { Id = 1, Nombre = "Shuco Clásico", Precio = 18.00m, Activo = true },
                new Producto { Id = 2, Nombre = "Refacción Mixta", Precio = 22.50m, Activo = true },
                new Producto { Id = 3, Nombre = "Licuado de Fresa", Precio = 15.00m, Activo = true },
                new Producto { Id = 4, Nombre = "Empanada de Pollo (Descontinuada)", Precio = 12.00m, Activo = false }
            );
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Carne).HasMaxLength(12).IsRequired();
            entity.Property(p => p.Estado).HasConversion<string>();

            entity.HasMany(p => p.Lineas)
                  .WithOne()
                  .HasForeignKey("PedidoId")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LineaPedido>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.PrecioUnitario).HasPrecision(10, 2);

            entity.HasOne(l => l.Producto)
                  .WithMany()
                  .HasForeignKey(l => l.ProductoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
