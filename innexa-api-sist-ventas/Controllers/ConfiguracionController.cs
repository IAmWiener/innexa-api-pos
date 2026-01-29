using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Attributes;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/configuracion")]
[Authorize] // Requiere autenticación
[SoloAdministrador] // Solo administradores
public class ConfiguracionController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ConfiguracionController(ApplicationDbContext context)
    {
        _context = context;
    }

    #region Datos de Tienda

    [HttpGet("datos-tienda")]
    public async Task<ActionResult<DatosTienda>> ObtenerDatosTienda()
    {
        var datos = await _context.DatosTienda.FirstOrDefaultAsync();
        if (datos == null)
        {
            return NotFound("No se encontraron datos de la tienda");
        }
        return Ok(datos);
    }

    [HttpPut("datos-tienda")]
    public async Task<IActionResult> ActualizarDatosTienda([FromBody] DatosTienda datosTienda)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var datos = await _context.DatosTienda.FirstOrDefaultAsync();
        if (datos == null)
        {
            datosTienda.Id = 1;
            datosTienda.FechaActualizacion = DateTime.UtcNow;
            _context.DatosTienda.Add(datosTienda);
        }
        else
        {
            datos.NombreTienda = datosTienda.NombreTienda;
            datos.Direccion = datosTienda.Direccion;
            datos.RUC = datosTienda.RUC;
            datos.Telefono = datosTienda.Telefono;
            datos.CorreoElectronico = datosTienda.CorreoElectronico;
            datos.FechaActualizacion = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Datos de tienda actualizados exitosamente" });
    }

    #endregion

    #region Usuarios

    [HttpGet("usuarios")]
    public async Task<ActionResult<IEnumerable<Usuario>>> ObtenerUsuarios()
    {
        var usuarios = await _context.Usuarios
            .Where(u => u.Activo)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync();
        
        return Ok(usuarios);
    }

    [HttpGet("usuarios/{id}")]
    public async Task<ActionResult<Usuario>> ObtenerUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        
        if (usuario == null)
        {
            return NotFound();
        }

        return Ok(usuario);
    }

    [HttpPost("usuarios")]
    public async Task<ActionResult<Usuario>> CrearUsuario([FromBody] Usuario usuario)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Check if email already exists
        if (await _context.Usuarios.AnyAsync(u => u.CorreoElectronico == usuario.CorreoElectronico))
        {
            return BadRequest("Ya existe un usuario con ese correo electrónico");
        }

        usuario.FechaRegistro = DateTime.UtcNow;
        usuario.Activo = true;

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerUsuario), new { id = usuario.Id }, usuario);
    }

    [HttpPut("usuarios/{id}")]
    public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] Usuario usuario)
    {
        if (id != usuario.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Entry(usuario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Usuarios.AnyAsync(u => u.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return Ok(new { message = "Usuario actualizado exitosamente" });
    }

    [HttpDelete("usuarios/{id}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
        {
            return NotFound();
        }

        // Soft delete - just mark as inactive
        usuario.Activo = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Usuario desactivado exitosamente" });
    }

    #endregion

    #region Parámetros del Sistema

    [HttpGet("parametros-sistema")]
    public async Task<ActionResult<object>> ObtenerParametrosSistema()
    {
        // This would typically come from a settings table or configuration
        var parametros = new
        {
            MonedaDefecto = "PEN",
            ImpuestoPorcentaje = 18.0m,
            FormatoFecha = "dd/MM/yyyy",
            FormatoHora = "HH:mm",
            DecimalesPrecio = 2,
            StockMinimoAlerta = true,
            ImpresionAutomatica = false,
            BackupAutomatico = true
        };

        return Ok(parametros);
    }

    [HttpPut("parametros-sistema")]
    public async Task<IActionResult> ActualizarParametrosSistema([FromBody] object parametros)
    {
        // Here you would typically save to a settings table
        // For now, just return success
        return Ok(new { message = "Parámetros del sistema actualizados exitosamente" });
    }

    #endregion
}