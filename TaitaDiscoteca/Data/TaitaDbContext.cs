using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Constants;
using TaitaDiscoteca.Models;

namespace TaitaDiscoteca.Data;

public class TaitaDbContext : DbContext
{
    public TaitaDbContext(DbContextOptions<TaitaDbContext> options) : base(options) { }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ───────────── Roles ─────────────
        modelBuilder.Entity<Rol>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.Property(x => x.Descripcion).HasMaxLength(200);
            e.HasIndex(x => x.Nombre).IsUnique();

            e.HasData(
                new Rol { IdRol = RolIds.Administrador, Nombre = RolNombres.Administrador, Descripcion = "Gestiona usuarios, productos y ventas de la discoteca." },
                new Rol { IdRol = RolIds.Vendedor, Nombre = RolNombres.Vendedor, Descripcion = "Registra ventas y consulta el inventario." });
        });

        // ───────────── Usuarios ─────────────
        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Correo).HasMaxLength(100).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
            e.Property(x => x.Estado).HasColumnType("bit");
            e.Property(x => x.FechaRegistro).HasColumnType("datetime");
            e.HasIndex(x => x.Correo).IsUnique();

            e.HasOne(x => x.Rol)
             .WithMany(x => x.Usuarios)
             .HasForeignKey(x => x.IdRol)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);

            // Contraseñas iniciales (solo desarrollo):
            //   admin@taita.com / Admin123*      vendedor@taita.com / Vendedor123*
            e.HasData(
                new Usuario
                {
                    IdUsuario = 1, Nombre = "Alex Martinez", Correo = "admin@taita.com",
                    PasswordHash = "PBKDF2-SHA256$600000$UooYBlnC4BVS9fMb2JeGXg==$s0VdjCBpQ++UwfpraLjQv/U0+n3OjoYg8Oe29nb1f9k=",
                    IdRol = RolIds.Administrador, Estado = true, FechaRegistro = new DateTime(2026, 1, 1)
                },
                new Usuario
                {
                    IdUsuario = 2, Nombre = "Carla Rojas", Correo = "vendedor@taita.com",
                    PasswordHash = "PBKDF2-SHA256$600000$rXoAKI/Ax8kwa8T9G2nIIA==$JKcThTGlvqJ5XdnlyzZzSpjk5Vpw8grynbEA4spCNKc=",
                    IdRol = RolIds.Vendedor, Estado = true, FechaRegistro = new DateTime(2026, 1, 1)
                });
        });

        // ───────────── Categorías ─────────────
        modelBuilder.Entity<Categoria>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Nombre).IsUnique();

            e.HasData(
                new Categoria { IdCategoria = 1, Nombre = "Licores" },
                new Categoria { IdCategoria = 2, Nombre = "Cervezas" },
                new Categoria { IdCategoria = 3, Nombre = "Bebidas" },
                new Categoria { IdCategoria = 4, Nombre = "Cócteles" });
        });

        // ───────────── Productos ─────────────
        modelBuilder.Entity<Producto>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Precio).HasColumnType("decimal(10,2)");
            e.Property(x => x.Estado).HasColumnType("bit");
            e.Property(x => x.FechaRegistro).HasColumnType("datetime");
            e.HasIndex(x => x.Nombre).IsUnique();

            e.HasOne(x => x.Categoria)
             .WithMany(x => x.Productos)
             .HasForeignKey(x => x.IdCategoria)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Productos_Precio", "[Precio] > 0");
                t.HasCheckConstraint("CK_Productos_Stock", "[Stock] >= 0");
            });

            e.HasData(
                new Producto { IdProducto = 1, Nombre = "Cerveza Heineken", IdCategoria = 2, Precio = 15.00m, Stock = 45, Estado = true, FechaRegistro = new DateTime(2026, 1, 1) },
                new Producto { IdProducto = 2, Nombre = "Ron Barceló", IdCategoria = 1, Precio = 120.00m, Stock = 18, Estado = true, FechaRegistro = new DateTime(2026, 1, 1) },
                new Producto { IdProducto = 3, Nombre = "Vodka Absolut", IdCategoria = 1, Precio = 110.00m, Stock = 12, Estado = true, FechaRegistro = new DateTime(2026, 1, 1) },
                new Producto { IdProducto = 4, Nombre = "Red Bull", IdCategoria = 3, Precio = 12.00m, Stock = 5, Estado = true, FechaRegistro = new DateTime(2026, 1, 1) });
        });

        // ───────────── Ventas ─────────────
        modelBuilder.Entity<Venta>(e =>
        {
            e.Property(x => x.Total).HasColumnType("decimal(10,2)");
            e.Property(x => x.MetodoPago).HasMaxLength(30).IsRequired();
            e.Property(x => x.FechaVenta).HasColumnType("datetime");
            e.HasIndex(x => x.FechaVenta);

            e.HasOne(x => x.Usuario)
             .WithMany(x => x.Ventas)
             .HasForeignKey(x => x.IdUsuario)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Ventas_Total", "[Total] > 0");
                t.HasCheckConstraint("CK_Ventas_MetodoPago", "[MetodoPago] IN ('Efectivo', 'Yape', 'Plin', 'Tarjeta')");
            });
        });

        // ───────────── Detalle de venta ─────────────
        modelBuilder.Entity<DetalleVenta>(e =>
        {
            e.Property(x => x.PrecioUnitario).HasColumnType("decimal(10,2)");

            e.HasOne(x => x.Venta)
             .WithMany(x => x.Detalles)
             .HasForeignKey(x => x.IdVenta)
             .IsRequired()
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.Producto)
             .WithMany(x => x.Detalles)
             .HasForeignKey(x => x.IdProducto)
             .IsRequired()
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.IdVenta, x.IdProducto }).IsUnique();

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_DetalleVenta_Cantidad", "[Cantidad] > 0");
                t.HasCheckConstraint("CK_DetalleVenta_Precio", "[PrecioUnitario] > 0");
            });
        });
    }
}
