using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PideYa.Application.Interfaces;
using PideYa.Application.Services;
using PideYa.Infrastructure.Persistence;
using PideYa.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=pideya.db";

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PideYaDb>(
    options => options.UseSqlite(connectionString),
    ServiceLifetime.Scoped);

builder.Services.AddScoped<IProductoRepository, ProductoRepositoryEf>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepositoryEf>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

var culturaGt = new CultureInfo("es-GT");
CultureInfo.DefaultThreadCurrentCulture = culturaGt;
CultureInfo.DefaultThreadCurrentUICulture = culturaGt;

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Pedidos}/{action=Crear}/{id?}")
    .WithStaticAssets();

app.Run();
