using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Models.Entities;

namespace innexa_api_sist_ventas.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // DbSets
    public DbSet<Category> Categorias { get; set; }
    public DbSet<Product> Productos { get; set; }
    public DbSet<Customer> Clientes { get; set; }
    public DbSet<Sale> Ventas { get; set; }
    public DbSet<SaleItem> DetallesVenta { get; set; }
    public DbSet<CashMovement> MovimientosCaja { get; set; }
    public DbSet<CashRegister> RegistrosCaja { get; set; }
    public DbSet<DatosTienda> DatosTienda { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar nombres de tablas en español
        modelBuilder.Entity<Category>().ToTable("categorias");
        modelBuilder.Entity<Product>().ToTable("productos");
        modelBuilder.Entity<Customer>().ToTable("clientes");
        modelBuilder.Entity<Sale>().ToTable("ventas");
        modelBuilder.Entity<SaleItem>().ToTable("detalles_venta");
        modelBuilder.Entity<CashMovement>().ToTable("movimientos_caja");
        modelBuilder.Entity<CashRegister>().ToTable("registros_caja");
        modelBuilder.Entity<DatosTienda>().ToTable("datos_tienda");
        modelBuilder.Entity<Usuario>().ToTable("usuarios");

        // Configure decimal precision with new field names
        modelBuilder.Entity<Product>()
            .Property(p => p.Precio)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.Subtotal)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.PorcentajeDescuento)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.MontoDescuento)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.MontoImpuesto)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.Total)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.MontoRecibido)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<Sale>()
            .Property(s => s.Cambio)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<SaleItem>()
            .Property(si => si.PrecioUnitario)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<SaleItem>()
            .Property(si => si.PrecioTotal)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<CashMovement>()
            .Property(cm => cm.Monto)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<CashRegister>()
            .Property(cr => cr.MontoInicial)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<CashRegister>()
            .Property(cr => cr.MontoActual)
            .HasColumnType("decimal(10,2)");

        modelBuilder.Entity<CashRegister>()
            .Property(cr => cr.MontoCierre)
            .HasColumnType("decimal(10,2)");

        // Configure relationships with new field names
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Sale>()
            .HasOne(s => s.Cliente)
            .WithMany(c => c.Ventas)
            .HasForeignKey(s => s.ClienteId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Venta)
            .WithMany(s => s.DetallesVenta)
            .HasForeignKey(si => si.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Producto)
            .WithMany(p => p.DetallesVenta)
            .HasForeignKey(si => si.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CashMovement>()
            .HasOne(cm => cm.Venta)
            .WithMany()
            .HasForeignKey(cm => cm.VentaId)
            .OnDelete(DeleteBehavior.SetNull);

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Nombre = "Dama", Descripcion = "Ropa para dama", Activo = true, FechaCreacion = DateTime.UtcNow },
            new Category { Id = 2, Nombre = "Caballero", Descripcion = "Ropa para caballero", Activo = true, FechaCreacion = DateTime.UtcNow },
            new Category { Id = 3, Nombre = "Costa", Descripcion = "Ropa de playa y costa", Activo = true, FechaCreacion = DateTime.UtcNow }
        );

        // Products
        modelBuilder.Entity<Product>().HasData(
            new Product 
            { 
                Id = 1, 
                Codigo = "CAB-001", 
                Nombre = "Camisa Lino Blanca", 
                Descripcion = "Camisa de lino blanca para caballero",
                Precio = 285.00m, 
                Inventario = 15, 
                InventarioMinimo = 5,
                CategoriaId = 2, 
                Tallas = "[\"S\", \"M\", \"L\", \"XL\"]", 
                Colores = "[\"Blanco\", \"Azul\"]", 
                Activo = true, 
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 2, 
                Codigo = "DAM-045", 
                Nombre = "Vestido Floral Rosa", 
                Descripcion = "Vestido con estampado floral en color rosa",
                Precio = 420.00m, 
                Inventario = 8, 
                InventarioMinimo = 3,
                CategoriaId = 1, 
                Tallas = "[\"XS\", \"S\", \"M\", \"L\"]", 
                Colores = "[\"Rosa\", \"Verde\"]", 
                Activo = true, 
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 3, 
                Codigo = "COS-023", 
                Nombre = "Bermuda Costa Azul", 
                Descripcion = "Bermuda para playa en color azul",
                Precio = 195.00m, 
                Inventario = 12, 
                InventarioMinimo = 4,
                CategoriaId = 3, 
                Tallas = "[\"28\", \"30\", \"32\", \"34\"]", 
                Colores = "[\"Azul\", \"Beige\"]", 
                Activo = true, 
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 4, 
                Codigo = "DAM-012", 
                Nombre = "Blusa Manga Corta", 
                Descripcion = "Blusa de manga corta para dama",
                Precio = 180.00m, 
                Inventario = 20, 
                InventarioMinimo = 6,
                CategoriaId = 1, 
                Tallas = "[\"S\", \"M\", \"L\"]", 
                Colores = "[\"Blanco\", \"Negro\", \"Rosa\"]", 
                Activo = true, 
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            },
            new Product 
            { 
                Id = 5, 
                Codigo = "CAB-028", 
                Nombre = "Pantalón Chino", 
                Descripcion = "Pantalón chino clásico para caballero",
                Precio = 340.00m, 
                Inventario = 10, 
                InventarioMinimo = 3,
                CategoriaId = 2, 
                Tallas = "[\"30\", \"32\", \"34\", \"36\"]", 
                Colores = "[\"Negro\", \"Gris\", \"Beige\"]", 
                Activo = true, 
                FechaCreacion = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow
            }
        );

        // Sample customer
        modelBuilder.Entity<Customer>().HasData(
            new Customer 
            { 
                Id = 1, 
                Nombres = "Cliente", 
                Apellidos = "General", 
                Telefono = "0000000000",
                CorreoElectronico = "general@cliente.com",
                Activo = true, 
                FechaCreacion = DateTime.UtcNow 
            }
        );

        // Initial cash register
        modelBuilder.Entity<CashRegister>().HasData(
            new CashRegister 
            { 
                Id = 1, 
                MontoInicial = 2000.00m, 
                MontoActual = 2745.50m, 
                Abierto = true, 
                FechaApertura = DateTime.UtcNow.Date.AddHours(8).AddMinutes(51), // 18:51 from the image
                NotasApertura = "Apertura de caja del día" 
            }
        );

        // Sample sales
        var saleDate = DateTime.UtcNow.Date;
        modelBuilder.Entity<Sale>().HasData(
            new Sale 
            { 
                Id = 1, 
                NumeroVenta = "001", 
                ClienteId = 1,
                Subtotal = 425.00m, 
                PorcentajeDescuento = 0, 
                MontoDescuento = 0, 
                MontoImpuesto = 68.00m, // 16% IVA
                Total = 425.00m, 
                MetodoPago = MetodoPago.Tarjeta, 
                Estado = EstadoVenta.Completada,
                MontoRecibido = 425.00m,
                Cambio = 0,
                FechaVenta = saleDate.AddHours(14).AddMinutes(35), // 14:35
                Notas = "Venta #001"
            },
            new Sale 
            { 
                Id = 2, 
                NumeroVenta = "002", 
                ClienteId = 1,
                Subtotal = 180.00m, 
                PorcentajeDescuento = 0, 
                MontoDescuento = 0, 
                MontoImpuesto = 28.80m, // 16% IVA
                Total = 180.00m, 
                MetodoPago = MetodoPago.Efectivo, 
                Estado = EstadoVenta.Completada,
                MontoRecibido = 200.00m,
                Cambio = 20.00m,
                FechaVenta = saleDate.AddHours(14).AddMinutes(28), // 14:28
                Notas = "Venta #002"
            }
        );

        // Store data
        modelBuilder.Entity<DatosTienda>().HasData(
            new DatosTienda
            {
                Id = 1,
                NombreTienda = "Harbor America",
                Direccion = "Av. Principal 123, Lima, Perú",
                RUC = "20123456789",
                Telefono = "(01) 234-5678",
                CorreoElectronico = "ventas@harboramerica.com",
                FechaActualizacion = DateTime.UtcNow
            }
        );

        // Sample users
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                NombreCompleto = "Admin Principal",
                CorreoElectronico = "admin@pos.com",
                ContrasenaHash = "hashed_password", // In real app, properly hash this
                Rol = RolUsuario.Administrador,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            },
            new Usuario
            {
                Id = 2,
                NombreCompleto = "María García",
                CorreoElectronico = "maria@pos.com",
                ContrasenaHash = "hashed_password",
                Rol = RolUsuario.Cajero,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            },
            new Usuario
            {
                Id = 3,
                NombreCompleto = "Carlos Encargado",
                CorreoElectronico = "carlos@pos.com",
                ContrasenaHash = "hashed_password",
                Rol = RolUsuario.Encargado,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            }
        );
    }
}