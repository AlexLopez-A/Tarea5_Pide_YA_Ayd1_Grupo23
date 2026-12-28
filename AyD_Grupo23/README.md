# Mini PideYa — Tarea 5 (Análisis y Diseño de Sistemas 1, USAC)

Solución web en **.NET 10**, **ASP.NET Core MVC** y **Arquitectura Limpia** para la gestión de pedidos de cafetería estudiantil (**HU-01: Armar pedido** y **HU-05: Mis pedidos**).

## Requisitos previos e instalación

Para compilar, migrar la base de datos y ejecutar la solución necesitas tener instalado lo siguiente:

### 1. .NET 10 SDK (obligatorio)
- **Windows:** Descarga e instala el instalador desde [dotnet.microsoft.com/download/dotnet/10.0](https://dotnet.microsoft.com/download/dotnet/10.0) o usando `winget`:
  ```powershell
  winget install Microsoft.DotNet.SDK.10
  ```
- **Linux (Ubuntu / Debian):**
  ```bash
  sudo apt-get update && sudo apt-get install -y dotnet-sdk-10.0
  ```
  *(Si tu distribución aún no incluye el paquete en el repositorio por defecto, puedes instalarlo con el script oficial de Microsoft:)*
  ```bash
  curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0
  export PATH="$HOME/.dotnet:$PATH"
  ```
- **macOS (Homebrew):**
  ```bash
  brew install --cask dotnet-sdk
  ```
- **Verificar instalación:**
  ```bash
  dotnet --version
  ```

### 2. Herramienta CLI de Entity Framework Core (`dotnet-ef`) (obligatorio para migraciones)
Una vez instalado el SDK de .NET 10, instala globalmente `dotnet-ef`:
```bash
dotnet tool install --global dotnet-ef
```
- **Nota en Linux/macOS:** asegúrate de tener `~/.dotnet/tools` en tu `PATH`:
  ```bash
  export PATH="$PATH:$HOME/.dotnet/tools"
  ```
- **Verificar instalación:**
  ```bash
  dotnet ef --version
  ```

### 3. SQLite (incluido en el paquete NuGet)
No requiere instalación de servidor externo: `Microsoft.EntityFrameworkCore.Sqlite` embebe el motor de SQLite y crea el archivo local `pideya.db` automáticamente al aplicar la migración. *(Opcionalmente puedes instalar **DB Browser for SQLite** o la extensión **SQLite Viewer** en VS Code para inspeccionar las tablas).*

### 4. Editor / IDE recomendado
- **Visual Studio Code** con la extensión **C# Dev Kit** (`ms-dotnettools.csdevkit`), o **Visual Studio** / **JetBrains Rider**.

### 5. Herramientas para renderizar los diagramas PlantUML (opcional, para entrega en PDF)
Los diagramas en `docs/uml/*.puml` se pueden exportar a PNG/SVG/PDF con cualquiera de estas opciones:
- **VS Code:** Instala la extensión **PlantUML** (`jebbs.plantuml`) junto con **Java** y **Graphviz**:
  - **Linux (Ubuntu/Debian):** `sudo apt-get install -y default-jre graphviz`
  - **Windows:** `winget install EclipseAdoptium.Temurin.21.JRE Graphviz.Graphviz`
  - **macOS:** `brew install openjdk graphviz`
- **En línea:** Copia el contenido de cada archivo `.puml` en [plantuml.com/plantuml](https://www.plantuml.com/plantuml).

## Estructura de la solución (`PideYa.slnx`)

- `src/PideYa.Domain`: Modelo de dominio rico en C# puro (sin referencias a EF Core ni atributos de persistencia).
- `src/PideYa.Application`: Interfaces de repositorios/servicios y casos de uso (`PedidoService`, `MenuService`). Referencia únicamente a `PideYa.Domain`.
- `src/PideYa.Infrastructure`: `PideYaDb` (EF Core + SQLite), configuración Fluent API, *seed data* en quetzales y repositorios (`PedidoRepositoryEf`, `ProductoRepositoryEf`).
- `src/PideYa.Web`: Aplicación ASP.NET Core MVC con ViewModels, `PedidosController` y vistas Razor con Tag Helpers.

> **Nota sobre autenticación simulada:** Para ejecutar y probar inmediatamente sin flujo de login complejo, `PedidosController.ObtenerCarneActual()` utiliza `User.Identity?.Name ?? "202100171"`.

## Comandos de ejecución paso a paso

1. **Restaurar dependencias y compilar la solución:**
   ```bash
   dotnet restore PideYa.slnx
   dotnet build PideYa.slnx
   ```

2. **Crear y aplicar la migración inicial en SQLite:**
   ```bash
   dotnet ef migrations add InitialCreate --project src/PideYa.Infrastructure --startup-project src/PideYa.Web
   dotnet ef database update --project src/PideYa.Infrastructure --startup-project src/PideYa.Web
   ```

3. **Ejecutar la aplicación web:**
   ```bash
   dotnet run --project src/PideYa.Web
   ```
   Luego abre en el navegador `http://localhost:5080` (o `https://localhost:7080`).

## Tabla de trazabilidad por historia (HU-01 y HU-05)

| Elemento | HU-01 (Armar pedido) | HU-05 (Mis pedidos) |
| --- | --- | --- |
| **URL y verbo HTTP** | `GET /Pedidos/Crear` y `POST /Pedidos/Crear` | `GET /Pedidos/MisPedidos` |
| **Controlador y acción** | `PedidosController.Crear()` y `PedidosController.Crear(CrearPedidoVm)` | `PedidosController.MisPedidos()` |
| **Modelo de entrada / vista** | `CrearPedidoVm` (`ProductoId`, `Cantidad`) | `List<MisPedidosItemVm>` (`PedidoId`, `Fecha`, `Estado`, `Total`, `PuedeRecoger`) |
| **Vista Razor** | `Views/Pedidos/Crear.cshtml` | `Views/Pedidos/MisPedidos.cshtml` |
| **Servicio e interfaces** | `IMenuService` (`MenuService.ActivosAsync`), `IPedidoService` (`PedidoService.CrearAsync`) | `IPedidoService` (`PedidoService.DelDiaAsync`) |
| **Componentes que toca** | `PideYa.Web` → `PideYa.Application` → `PideYa.Domain` / `PideYa.Infrastructure` → `SQLite` | `PideYa.Web` → `PideYa.Application` → `PideYa.Domain` / `PideYa.Infrastructure` → `SQLite` |
| **Nodo / entorno** | Navegador (`«device»`) ↔ Servidor ASP.NET Core 10 (`«node»`) ↔ `pideya.db` (`«artifact»`) | Navegador (`«device»`) ↔ Servidor ASP.NET Core 10 (`«node»`) ↔ `pideya.db` (`«artifact»`) |

## Diagramas UML (PlantUML)

Los diagramas fuente consistentes con la implementación se encuentran en `docs/uml/`:
- [`docs/uml/clases-mvc.puml`](docs/uml/clases-mvc.puml)
- [`docs/uml/componentes.puml`](docs/uml/componentes.puml)
- [`docs/uml/despliegue.puml`](docs/uml/despliegue.puml)
