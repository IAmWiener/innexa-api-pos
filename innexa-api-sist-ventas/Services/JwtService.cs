using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Models.DTOs;

namespace innexa_api_sist_ventas.Services;

public interface IJwtService
{
    string GenerarToken(Usuario usuario);
    ClaimsPrincipal? ValidarToken(string token);
    string HashearContrasena(string contrasena);
    bool VerificarContrasena(string contrasena, string hash);
    List<string> ObtenerPermisosPorRol(RolUsuario rol);
}

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly string _secretKey;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
        _secretKey = _configuration["Jwt:SecretKey"] ?? "super-secret-key-innexa-pos-2026-debe-ser-muy-larga-para-seguridad";
    }

    public string GenerarToken(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.Email, usuario.CorreoElectronico),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
            new Claim("RolId", ((int)usuario.Rol).ToString())
        };

        // Agregar permisos específicos según el rol
        var permisos = ObtenerPermisosPorRol(usuario.Rol);
        foreach (var permiso in permisos)
        {
            claims.Add(new Claim("permission", permiso));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "innexa-pos-api",
            audience: _configuration["Jwt:Audience"] ?? "innexa-pos-frontend",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8), // 8 horas de validez
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? ValidarToken(string token)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_secretKey);

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"] ?? "innexa-pos-api",
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"] ?? "innexa-pos-frontend",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            return tokenHandler.ValidateToken(token, parameters, out _);
        }
        catch
        {
            return null;
        }
    }

    public string HashearContrasena(string contrasena)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, 10000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);

        var hashBytes = new byte[48];
        Array.Copy(salt, 0, hashBytes, 0, 16);
        Array.Copy(hash, 0, hashBytes, 16, 32);

        return Convert.ToBase64String(hashBytes);
    }

    public bool VerificarContrasena(string contrasena, string hash)
    {
        try
        {
            var hashBytes = Convert.FromBase64String(hash);
            var salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            using var pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, 10000, HashAlgorithmName.SHA256);
            var computedHash = pbkdf2.GetBytes(32);

            for (int i = 0; i < 32; i++)
            {
                if (hashBytes[i + 16] != computedHash[i])
                    return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<string> ObtenerPermisosPorRol(RolUsuario rol)
    {
        return rol switch
        {
            RolUsuario.Administrador => new List<string>
            {
                "ver_dashboard",
                "gestionar_productos", "ver_productos", "crear_productos", "editar_productos", "eliminar_productos",
                "gestionar_categorias", "ver_categorias", "crear_categorias", "editar_categorias", "eliminar_categorias",
                "gestionar_inventario", "ver_inventario", "ajustar_inventario", "ver_movimientos_inventario",
                "gestionar_clientes", "ver_clientes", "crear_clientes", "editar_clientes", "eliminar_clientes",
                "procesar_ventas", "ver_ventas", "cancelar_ventas", "procesar_devoluciones",
                "gestionar_caja", "abrir_caja", "cerrar_caja", "ver_estado_caja", "registrar_movimientos_caja",
                "ver_reportes", "reportes_ventas", "reportes_inventario", "reportes_clientes", "exportar_reportes",
                "gestionar_configuracion", "configurar_tienda", "gestionar_usuarios", "configurar_impresora",
                "backup_sistema", "restaurar_sistema"
            },
            RolUsuario.Encargado => new List<string>
            {
                "ver_dashboard",
                "gestionar_productos", "ver_productos", "crear_productos", "editar_productos",
                "gestionar_categorias", "ver_categorias", "crear_categorias", "editar_categorias",
                "gestionar_inventario", "ver_inventario", "ajustar_inventario", "ver_movimientos_inventario",
                "gestionar_clientes", "ver_clientes", "crear_clientes", "editar_clientes",
                "procesar_ventas", "ver_ventas", "cancelar_ventas", "procesar_devoluciones",
                "gestionar_caja", "ver_estado_caja", "registrar_movimientos_caja",
                "ver_reportes", "reportes_ventas", "reportes_inventario", "reportes_clientes"
            },
            RolUsuario.Cajero => new List<string>
            {
                "ver_dashboard",
                "ver_productos",
                "ver_clientes", "crear_clientes",
                "procesar_ventas", "ver_ventas", "procesar_devoluciones",
                "ver_estado_caja"
            },
            _ => new List<string>()
        };
    }
}