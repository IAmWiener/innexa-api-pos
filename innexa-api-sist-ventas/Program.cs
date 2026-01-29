using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Services;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["SecretKey"] ?? "super-secret-key-innexa-pos-2026-debe-ser-muy-larga-para-seguridad";
var issuer = jwtSettings["Issuer"] ?? "innexa-pos-api";
var audience = jwtSettings["Audience"] ?? "innexa-pos-frontend";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ValidateIssuer = true,
        ValidIssuer = issuer,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Add JWT Service
builder.Services.AddScoped<IJwtService, JwtService>();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder =>
        {
            builder
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Innexa POS API", 
        Version = "v1",
        Description = "API para sistema de punto de venta"
    });
});

var app = builder.Build();

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {        
        // Crear la base de datos si no existe (sin eliminar primero)
        bool created = await context.Database.EnsureCreatedAsync();
        if (created)
        {
            Console.WriteLine("Base de datos MySQL creada exitosamente.");
        }
        else
        {
            Console.WriteLine("Base de datos MySQL ya existía.");
        }
        
        // Seed data if needed
        if (!context.Categorias.Any())
        {
            await SeedDataMySQL(context);
            Console.WriteLine("Datos de prueba insertados en MySQL.");
        }
        else
        {
            Console.WriteLine("Los datos ya existen en la base de datos.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error con la base de datos MySQL: {ex.Message}");
        // Intentar crear la base de datos manualmente
        await CreateDatabaseIfNotExists();
        Console.WriteLine("Intentando crear base de datos manualmente...");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Innexa POS API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

async Task CreateDatabaseIfNotExists()
{
    try
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        var connectionStringBuilder = new MySqlConnector.MySqlConnectionStringBuilder(connectionString);
        var databaseName = connectionStringBuilder.Database;
        connectionStringBuilder.Database = null; // Conectar al servidor sin base de datos específica
        
        using var connection = new MySqlConnector.MySqlConnection(connectionStringBuilder.ToString());
        await connection.OpenAsync();
        
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE IF NOT EXISTS `{databaseName}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
        await command.ExecuteNonQueryAsync();
        
        Console.WriteLine($"Base de datos '{databaseName}' creada o verificada exitosamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error creando base de datos: {ex.Message}");
    }
}

async Task SeedDataMySQL(ApplicationDbContext context)
{
    // Crear categorías
    var categorias = new[]
    {
        new Category { Nombre = "Bebidas", Descripcion = "Bebidas frías y calientes", Activo = true },
        new Category { Nombre = "Snacks", Descripcion = "Botanas y dulces", Activo = true },
        new Category { Nombre = "Comida", Descripcion = "Alimentos preparados", Activo = true },
        new Category { Nombre = "Panadería", Descripcion = "Pan y productos horneados", Activo = true },
        new Category { Nombre = "Lácteos", Descripcion = "Productos lácteos", Activo = true }
    };
    context.Categorias.AddRange(categorias);
    await context.SaveChangesAsync();

    // Crear productos
    var productos = new[]
    {
        new Product { Codigo = "BEB001", Nombre = "Coca Cola", Descripcion = "Refresco de cola 600ml", Precio = 25.00m, Inventario = 100, InventarioMinimo = 10, CategoriaId = categorias[0].Id, Activo = true },
        new Product { Codigo = "BEB002", Nombre = "Agua Embotellada", Descripcion = "Agua purificada 500ml", Precio = 15.00m, Inventario = 150, InventarioMinimo = 20, CategoriaId = categorias[0].Id, Activo = true },
        new Product { Codigo = "SNK001", Nombre = "Papas Fritas", Descripcion = "Papas fritas sabor natural", Precio = 18.50m, Inventario = 75, InventarioMinimo = 15, CategoriaId = categorias[1].Id, Activo = true },
        new Product { Codigo = "COM001", Nombre = "Sandwich Jamón", Descripcion = "Sandwich de jamón y queso", Precio = 35.00m, Inventario = 25, InventarioMinimo = 5, CategoriaId = categorias[2].Id, Activo = true },
        new Product { Codigo = "PAN001", Nombre = "Pan Dulce", Descripcion = "Concha de vainilla", Precio = 12.00m, Inventario = 50, InventarioMinimo = 10, CategoriaId = categorias[3].Id, Activo = true }
    };
    context.Productos.AddRange(productos);
    await context.SaveChangesAsync();

    // Crear clientes
    var clientes = new[]
    {
        new Customer { Nombres = "Juan", Apellidos = "Pérez García", Telefono = "555-1234", CorreoElectronico = "juan.perez@email.com", Direccion = "Calle Principal 123", Activo = true },
        new Customer { Nombres = "María", Apellidos = "López Martínez", Telefono = "555-5678", CorreoElectronico = "maria.lopez@email.com", Direccion = "Av. Central 456", Activo = true },
        new Customer { Nombres = "Carlos", Apellidos = "Rodríguez Sánchez", Telefono = "555-9012", CorreoElectronico = "carlos.rodriguez@email.com", Direccion = "Colonia Norte 789", Activo = true }
    };
    context.Clientes.AddRange(clientes);
    await context.SaveChangesAsync();

    // Crear datos de tienda
    var datosTienda = new DatosTienda
    {
        NombreTienda = "Tienda Innexa",
        Direccion = "Calle Comercio 123, Centro",
        Telefono = "555-0000",
        CorreoElectronico = "contacto@innexa.com",
        RUC = "INNEXA123456"
    };
    context.DatosTienda.Add(datosTienda);
    await context.SaveChangesAsync();

    // Crear usuario administrador
    var usuario = new Usuario
    {
        NombreCompleto = "Administrador",
        CorreoElectronico = "admin@innexa.com",
        ContrasenaHash = "admin123", // En producción debería estar hasheado
        Rol = RolUsuario.Administrador,
        Activo = true
    };
    context.Usuarios.Add(usuario);
    await context.SaveChangesAsync();
}
