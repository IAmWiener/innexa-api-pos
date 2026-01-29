using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Services;

namespace innexa_api_sist_ventas.Extensions;

public static class SeedDataExtensions
{
    public static async Task SeedUsuariosCompatiblesFigmaAsync(this ApplicationDbContext context, JwtService jwtService)
    {
        // Verificar si ya existen usuarios
        if (await context.Usuarios.AnyAsync()) 
            return;

        var usuarios = new[]
        {
            new Usuario
            {
                NombreCompleto = "Administrador",
                CorreoElectronico = "admin@innexa.com",
                NombreUsuario = "admin", // Usuario para Figma
                ContrasenaHash = jwtService.HashearContrasena("admin"), // Contraseña para Figma
                Rol = RolUsuario.Administrador,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            },
            new Usuario
            {
                NombreCompleto = "Encargado de Tienda",
                CorreoElectronico = "encargado@innexa.com", 
                NombreUsuario = "encargado", // Usuario para Figma
                ContrasenaHash = jwtService.HashearContrasena("encargado"), // Contraseña para Figma
                Rol = RolUsuario.Encargado,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            },
            new Usuario
            {
                NombreCompleto = "Cajero Principal",
                CorreoElectronico = "cajero@innexa.com",
                NombreUsuario = "cajero", // Usuario para Figma
                ContrasenaHash = jwtService.HashearContrasena("cajero"), // Contraseña para Figma
                Rol = RolUsuario.Cajero,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            }
        };

        context.Usuarios.AddRange(usuarios);
        await context.SaveChangesAsync();
    }
}