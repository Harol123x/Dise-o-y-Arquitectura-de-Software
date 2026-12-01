# Taita Discoteca · Sistema de gestión (ASP.NET Core MVC)

Mismo esquema que `GuildaAventureros` (.NET 10 · MVC · EF Core Code First · SQL Server),
con el diseño de las 5 pantallas de Taita: Login, Inicio, Productos, Ventas y Usuarios.

## Puesta en marcha

1. Abre `TaitaDiscoteca.slnx` en Visual Studio.
2. Revisa la cadena de conexión en `TaitaDiscoteca/appsettings.json` (`ConnectionStrings:TaitaDb`);
   viene con el mismo servidor que usaste en la Guilda (`DESKTOP-5HI13DI\SQLEXPRESS`).
3. Consola del Administrador de paquetes (proyecto `TaitaDiscoteca`):

   ```powershell
   Add-Migration CreacionDBTaita
   Update-Database
   ```
   (o con CLI: `dotnet ef migrations add CreacionDBTaita` y `dotnet ef database update`)
4. Ejecuta (F5) → `https://localhost:7200`.

## Usuarios iniciales (solo desarrollo)

| Rol           | Correo               | Contraseña    |
|---------------|----------------------|---------------|
| Administrador | admin@taita.com      | Admin123*     |
| Vendedor      | vendedor@taita.com   | Vendedor123*  |

## Arquitectura

| Capa / carpeta | Contenido |
|---|---|
| `Models/` | `Rol`, `Usuario`, `Categoria`, `Producto`, `Venta`, `DetalleVenta` |
| `Data/TaitaDbContext.cs` | Mapeo, restricciones CHECK, índices únicos y datos semilla (roles, usuarios, categorías y los 4 productos del diseño) |
| `Controllers/` | `Account` (login/logout), `Home` (dashboard), `Productos`, `Ventas`, `Usuarios` |
| `Services/` | `PasswordService` (PBKDF2-SHA256, igual que la Guilda) y `DetalleVentaParser` |
| `ViewModels/` | Modelos de formulario y de pantalla |
| `Views/` | Razor con `_Layout` (sidebar + cabecera) y `_LayoutAuth` (login) |
| `wwwroot/css/site.css` | Todo el diseño (paleta oscura + morado `#a057ff`, fuente Outfit) |

## Reglas de negocio

- Toda la app exige sesión (cookie). **Usuarios** solo lo ve el rol Administrador.
- Login con correo + contraseña; "Recordarme" crea una cookie persistente de 14 días.
- **Productos**: nombre único; el estado se calcula (`Activo`, `Stock bajo` ≤ 10, `Agotado`, `Inactivo`).
- **Ventas**: el campo *Detalle de Productos* acepta `2 Cervezas Heineken, 1 Red Bull`
  (ignora mayúsculas, tildes y plurales). Cada producto se busca en el inventario, se valida el stock,
  se guarda el detalle y se **descuenta el stock** en una sola transacción.
  Si *Total* queda vacío se calcula con los precios del inventario.
- **Usuarios**: contraseña mínima de 8 caracteres con letras y números; un administrador no puede
  desactivarse a sí mismo; las cuentas inactivas no pueden iniciar sesión.
