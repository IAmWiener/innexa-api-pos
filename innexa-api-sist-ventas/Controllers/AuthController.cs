using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.DTOs;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Services;
using innexa_api_sist_ventas.Attributes;
using System.Security.Claims;

namespace innexa_api_sist_ventas.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthController(ApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    /// <summary>
    /// Iniciar sesión en el sistema
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginDto loginDto)
    {
        // Buscar usuario por nombre de usuario (compatible con Figma)
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == loginDto.NombreUsuario && u.Activo);

        if (usuario == null)
        {
            return BadRequest(new { mensaje = "Credenciales inválidas" });
        }

        // Verificar contraseña
        if (!_jwtService.VerificarContrasena(loginDto.Contrasena, usuario.ContrasenaHash))
        {
            return BadRequest(new { mensaje = "Credenciales inválidas" });
        }

        // Actualizar último acceso
        usuario.UltimoAcceso = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Generar token
        var token = _jwtService.GenerarToken(usuario);
        var permisos = _jwtService.ObtenerPermisosPorRol(usuario.Rol);

        var response = new LoginResponseDto
        {
            Token = token,
            Expiracion = DateTime.UtcNow.AddHours(8),
            Usuario = new UsuarioDto
            {
                Id = usuario.Id,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                CorreoElectronico = usuario.CorreoElectronico,
                Rol = usuario.Rol.ToString(),
                Activo = usuario.Activo,
                FechaRegistro = usuario.FechaRegistro,
                UltimoAcceso = usuario.UltimoAcceso
            },
            Permisos = permisos
        };

        return Ok(response);
    }

    /// <summary>
    /// Obtener información del usuario autenticado
    /// </summary>
    [HttpGet("perfil")]
    [Authorize]
    public async Task<ActionResult<UsuarioDto>> ObtenerPerfil()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == int.Parse(userId) && u.Activo);

        if (usuario == null)
        {
            return NotFound(new { mensaje = "Usuario no encontrado" });
        }

        var usuarioDto = new UsuarioDto
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            CorreoElectronico = usuario.CorreoElectronico,
            Rol = usuario.Rol.ToString(),
            Activo = usuario.Activo,
            FechaRegistro = usuario.FechaRegistro,
            UltimoAcceso = usuario.UltimoAcceso
        };

        return Ok(usuarioDto);
    }

    /// <summary>
    /// Cambiar contraseña del usuario autenticado
    /// </summary>
    [HttpPut("cambiar-contrasena")]
    [Authorize]
    public async Task<IActionResult> CambiarContrasena(CambiarContrasenaDto cambiarDto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == int.Parse(userId) && u.Activo);

        if (usuario == null)
        {
            return NotFound(new { mensaje = "Usuario no encontrado" });
        }

        // Verificar contraseña actual
        if (!_jwtService.VerificarContrasena(cambiarDto.ContrasenaActual, usuario.ContrasenaHash))
        {
            return BadRequest(new { mensaje = "La contraseña actual es incorrecta" });
        }

        // Actualizar contraseña
        usuario.ContrasenaHash = _jwtService.HashearContrasena(cambiarDto.NuevaContrasena);
        await _context.SaveChangesAsync();

        return Ok(new { mensaje = "Contraseña actualizada exitosamente" });
    }

    /// <summary>
    /// Obtener permisos del usuario autenticado
    /// </summary>
    [HttpGet("permisos")]
    [Authorize]
    public ActionResult<object> ObtenerPermisos()
    {
        var permisos = User.FindAll("permission").Select(c => c.Value).ToList();
        var rol = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            rol = rol,
            permisos = permisos
        });
    }

    /// <summary>
    /// Verificar si el token es válido
    /// </summary>
    [HttpPost("verificar-token")]
    public IActionResult VerificarToken([FromBody] string token)
    {
        var claims = _jwtService.ValidarToken(token);
        if (claims == null)
        {
            return BadRequest(new { valido = false, mensaje = "Token inválido o expirado" });
        }

        return Ok(new { valido = true, mensaje = "Token válido" });
    }

    /// <summary>
    /// Crear un nuevo usuario (solo administradores)
    /// </summary>
    [HttpPost("crear-usuario")]
    [SoloAdministrador]
    public async Task<ActionResult<UsuarioDto>> CrearUsuario(CrearUsuarioDto crearDto)
    {
        // Verificar si el correo ya existe
        var existeUsuario = await _context.Usuarios
            .AnyAsync(u => u.CorreoElectronico == crearDto.CorreoElectronico);

        if (existeUsuario)
        {
            return BadRequest(new { mensaje = "Ya existe un usuario con este correo electrónico" });
        }

        // Validar rol
        if (!Enum.IsDefined(typeof(RolUsuario), crearDto.Rol))
        {
            return BadRequest(new { mensaje = "Rol inválido" });
        }

        var usuario = new Usuario
        {
            NombreCompleto = crearDto.NombreCompleto,
            CorreoElectronico = crearDto.CorreoElectronico,
            ContrasenaHash = _jwtService.HashearContrasena(crearDto.Contrasena),
            Rol = (RolUsuario)crearDto.Rol,
            Activo = crearDto.Activo,
            FechaRegistro = DateTime.UtcNow
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        var usuarioDto = new UsuarioDto
        {
            Id = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            CorreoElectronico = usuario.CorreoElectronico,
            Rol = usuario.Rol.ToString(),
            Activo = usuario.Activo,
            FechaRegistro = usuario.FechaRegistro,
            UltimoAcceso = usuario.UltimoAcceso
        };

        return CreatedAtAction(nameof(ObtenerPerfil), new { id = usuario.Id }, usuarioDto);
    }

    /// <summary>
    /// Obtener información para el menú según el rol del usuario
    /// </summary>
    [HttpGet("menu")]
    [Authorize]
    public ActionResult<object> ObtenerMenu()
    {
        var rol = User.FindFirst(ClaimTypes.Role)?.Value;
        var permisos = User.FindAll("permission").Select(c => c.Value).ToList();

        var menu = GenerarMenuPorRol(rol!, permisos);

        return Ok(new
        {
            usuario = new
            {
                id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                nombre = User.FindFirst(ClaimTypes.Name)?.Value,
                rol = rol
            },
            menu = menu,
            permisos = permisos
        });
    }

    private object GenerarMenuPorRol(string rol, List<string> permisos)
    {
        var menuItems = new List<object>();

        // Dashboard - Todos los roles
        if (permisos.Contains("ver_dashboard"))
        {
            menuItems.Add(new
            {
                id = "dashboard",
                titulo = "Dashboard",
                icono = "dashboard",
                ruta = "/dashboard",
                orden = 1
            });
        }

        // Punto de Venta - Todos los roles
        if (permisos.Contains("procesar_ventas"))
        {
            menuItems.Add(new
            {
                id = "punto-venta",
                titulo = "Punto de Venta",
                icono = "point_of_sale",
                ruta = "/punto-venta",
                orden = 2
            });
        }

        // Productos - Admin y Supervisor
        if (permisos.Contains("ver_productos"))
        {
            var submenuProductos = new List<object>();

            if (permisos.Contains("gestionar_productos"))
                submenuProductos.Add(new { titulo = "Gestionar Productos", ruta = "/productos", icono = "inventory" });

            if (permisos.Contains("gestionar_categorias"))
                submenuProductos.Add(new { titulo = "Categorías", ruta = "/categorias", icono = "category" });

            menuItems.Add(new
            {
                id = "productos",
                titulo = "Productos",
                icono = "store",
                orden = 3,
                submenu = submenuProductos
            });
        }

        // Inventario - Admin y Supervisor
        if (permisos.Contains("ver_inventario"))
        {
            var submenuInventario = new List<object>();

            submenuInventario.Add(new { titulo = "Estado de Inventario", ruta = "/inventario", icono = "inventory_2" });

            if (permisos.Contains("ver_movimientos_inventario"))
                submenuInventario.Add(new { titulo = "Movimientos", ruta = "/inventario/movimientos", icono = "compare_arrows" });

            if (permisos.Contains("ajustar_inventario"))
                submenuInventario.Add(new { titulo = "Ajustes", ruta = "/inventario/ajustes", icono = "tune" });

            menuItems.Add(new
            {
                id = "inventario",
                titulo = "Inventario",
                icono = "warehouse",
                orden = 4,
                submenu = submenuInventario
            });
        }

        // Clientes - Todos los roles (con diferentes permisos)
        if (permisos.Contains("ver_clientes"))
        {
            menuItems.Add(new
            {
                id = "clientes",
                titulo = "Clientes",
                icono = "people",
                ruta = "/clientes",
                orden = 5
            });
        }

        // Caja - Todos los roles
        if (permisos.Contains("ver_estado_caja"))
        {
            var submenuCaja = new List<object>();

            submenuCaja.Add(new { titulo = "Estado de Caja", ruta = "/caja", icono = "account_balance_wallet" });

            if (permisos.Contains("gestionar_caja"))
            {
                submenuCaja.Add(new { titulo = "Movimientos", ruta = "/caja/movimientos", icono = "receipt" });
                submenuCaja.Add(new { titulo = "Cierre de Caja", ruta = "/caja/cierre", icono = "lock" });
            }

            menuItems.Add(new
            {
                id = "caja",
                titulo = "Caja",
                icono = "payments",
                orden = 6,
                submenu = submenuCaja
            });
        }

        // Reportes - Admin y Supervisor
        if (permisos.Contains("ver_reportes"))
        {
            var submenuReportes = new List<object>();

            if (permisos.Contains("reportes_ventas"))
                submenuReportes.Add(new { titulo = "Ventas", ruta = "/reportes/ventas", icono = "trending_up" });

            if (permisos.Contains("reportes_inventario"))
                submenuReportes.Add(new { titulo = "Inventario", ruta = "/reportes/inventario", icono = "assessment" });

            if (permisos.Contains("reportes_clientes"))
                submenuReportes.Add(new { titulo = "Clientes", ruta = "/reportes/clientes", icono = "people_alt" });

            menuItems.Add(new
            {
                id = "reportes",
                titulo = "Reportes",
                icono = "analytics",
                orden = 7,
                submenu = submenuReportes
            });
        }

        // Configuración - Solo Admin
        if (permisos.Contains("gestionar_configuracion"))
        {
            var submenuConfig = new List<object>();

            submenuConfig.Add(new { titulo = "Datos de Tienda", ruta = "/configuracion/tienda", icono = "store_mall_directory" });
            
            if (permisos.Contains("gestionar_usuarios"))
                submenuConfig.Add(new { titulo = "Usuarios", ruta = "/configuracion/usuarios", icono = "manage_accounts" });

            submenuConfig.Add(new { titulo = "Impresora", ruta = "/configuracion/impresora", icono = "print" });

            if (permisos.Contains("backup_sistema"))
                submenuConfig.Add(new { titulo = "Backup", ruta = "/configuracion/backup", icono = "backup" });

            menuItems.Add(new
            {
                id = "configuracion",
                titulo = "Configuración",
                icono = "settings",
                orden = 8,
                submenu = submenuConfig
            });
        }

        return menuItems.OrderBy(m => ((dynamic)m).orden).ToList();
    }
}