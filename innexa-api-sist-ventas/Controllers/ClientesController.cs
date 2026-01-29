using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize] // Requiere autenticación
public class ClientesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ClientesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerClientes(
        [FromQuery] string? buscar = null,
        [FromQuery] bool? activo = true,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        var query = _context.Clientes.AsQueryable();

        if (!string.IsNullOrEmpty(buscar))
        {
            query = query.Where(c => c.Nombres.Contains(buscar) || 
                                   c.Apellidos.Contains(buscar) || 
                                   c.Telefono!.Contains(buscar) || 
                                   c.CorreoElectronico!.Contains(buscar));
        }

        if (activo.HasValue)
        {
            query = query.Where(c => c.Activo == activo.Value);
        }

        // Obtener datos básicos de clientes
        var clientesBasicos = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Include(c => c.Ventas)
            .OrderBy(c => c.Nombres).ThenBy(c => c.Apellidos)
            .ToListAsync();

        // Procesar datos adicionales en memoria
        var clientes = clientesBasicos.Select(c => new
        {
            id = c.Id,
            nombres = c.Nombres,
            apellidos = c.Apellidos,
            nombreCompleto = $"{c.Nombres} {c.Apellidos}",
            telefono = c.Telefono,
            correoElectronico = c.CorreoElectronico,
            direccion = c.Direccion,
            activo = c.Activo,
            fechaCreacion = c.FechaCreacion,
            totalCompras = c.Ventas.Count(v => v.Estado == EstadoVenta.Completada),
            montoTotalCompras = c.Ventas.Where(v => v.Estado == EstadoVenta.Completada).Sum(v => v.Total),
            ultimaCompra = c.Ventas.Where(v => v.Estado == EstadoVenta.Completada)
                                  .OrderByDescending(v => v.FechaVenta)
                                  .FirstOrDefault()?.FechaVenta
        }).ToList();

        var total = await query.CountAsync();

        return Ok(new
        {
            clientes = clientes,
            total = total,
            pagina = pagina,
            tamanoPagina = tamanoPagina,
            totalPaginas = (int)Math.Ceiling(total / (double)tamanoPagina)
        });
    }

    [HttpGet("estadisticas")]
    public async Task<ActionResult<object>> ObtenerEstadisticas()
    {
        var totalClientes = await _context.Clientes.CountAsync(c => c.Activo);
        
        var ventasCompletadas = await _context.Ventas
            .Where(v => v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var totalCompras = ventasCompletadas.Count;
        var facturacionTotal = ventasCompletadas.Sum(v => v.Total);
        var ticketPromedio = totalCompras > 0 ? facturacionTotal / totalCompras : 0;

        var clientesConCompras = await _context.Clientes
            .Where(c => c.Activo && c.Ventas.Any(v => v.Estado == EstadoVenta.Completada))
            .CountAsync();

        var topClientes = await _context.Clientes
            .Where(c => c.Activo && c.Ventas.Any(v => v.Estado == EstadoVenta.Completada))
            .Select(c => new
            {
                id = c.Id,
                nombre = $"{c.Nombres} {c.Apellidos}",
                totalCompras = c.Ventas.Count(v => v.Estado == EstadoVenta.Completada),
                montoTotal = c.Ventas.Where(v => v.Estado == EstadoVenta.Completada).Sum(v => v.Total)
            })
            .OrderByDescending(c => c.montoTotal)
            .Take(5)
            .ToListAsync();

        return Ok(new
        {
            totalClientes = totalClientes,
            clientesActivos = clientesConCompras,
            totalCompras = totalCompras,
            facturacionTotal = facturacionTotal,
            ticketPromedio = ticketPromedio,
            topClientes = topClientes,
            tasaRetencion = totalClientes > 0 ? (clientesConCompras / (decimal)totalClientes) * 100 : 0
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> ObtenerCliente(int id)
    {
        var cliente = await _context.Clientes
            .Where(c => c.Id == id)
            .Select(c => new
            {
                id = c.Id,
                nombres = c.Nombres,
                apellidos = c.Apellidos,
                nombreCompleto = $"{c.Nombres} {c.Apellidos}",
                telefono = c.Telefono,
                correoElectronico = c.CorreoElectronico,
                direccion = c.Direccion,
                activo = c.Activo,
                fechaCreacion = c.FechaCreacion,
                totalCompras = c.Ventas.Count(v => v.Estado == EstadoVenta.Completada),
                montoTotalCompras = c.Ventas.Where(v => v.Estado == EstadoVenta.Completada).Sum(v => v.Total),
                ultimaCompra = c.Ventas.Where(v => v.Estado == EstadoVenta.Completada)
                                      .OrderByDescending(v => v.FechaVenta)
                                      .Select(v => v.FechaVenta)
                                      .FirstOrDefault()
            })
            .FirstOrDefaultAsync();

        if (cliente == null)
        {
            return NotFound("Cliente no encontrado");
        }

        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<object>> CrearCliente([FromBody] CrearClienteRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verificar si ya existe un cliente con el mismo correo
        if (!string.IsNullOrEmpty(request.CorreoElectronico) && 
            await _context.Clientes.AnyAsync(c => c.CorreoElectronico == request.CorreoElectronico))
        {
            return BadRequest("Ya existe un cliente con ese correo electrónico");
        }

        var cliente = new Customer
        {
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Telefono = request.Telefono,
            CorreoElectronico = request.CorreoElectronico,
            Direccion = request.Direccion,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerCliente), new { id = cliente.Id }, new 
        { 
            id = cliente.Id, 
            message = "Cliente creado exitosamente",
            cliente = new
            {
                id = cliente.Id,
                nombreCompleto = $"{cliente.Nombres} {cliente.Apellidos}",
                telefono = cliente.Telefono,
                correoElectronico = cliente.CorreoElectronico
            }
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> ActualizarCliente(int id, [FromBody] ActualizarClienteRequest request)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound("Cliente no encontrado");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verificar si el correo ya existe en otro cliente
        if (!string.IsNullOrEmpty(request.CorreoElectronico) &&
            await _context.Clientes.AnyAsync(c => c.CorreoElectronico == request.CorreoElectronico && c.Id != id))
        {
            return BadRequest("Ya existe otro cliente con ese correo electrónico");
        }

        cliente.Nombres = request.Nombres;
        cliente.Apellidos = request.Apellidos;
        cliente.Telefono = request.Telefono;
        cliente.CorreoElectronico = request.CorreoElectronico;
        cliente.Direccion = request.Direccion;
        cliente.Activo = request.Activo;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Cliente actualizado exitosamente" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarCliente(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound("Cliente no encontrado");
        }

        // Verificar si el cliente tiene ventas
        var tieneVentas = await _context.Ventas.AnyAsync(v => v.ClienteId == id);
        if (tieneVentas)
        {
            // Solo desactivar si tiene ventas
            cliente.Activo = false;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Cliente desactivado exitosamente (tiene ventas asociadas)" });
        }
        else
        {
            // Eliminar completamente si no tiene ventas
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Cliente eliminado exitosamente" });
        }
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<object>>> BuscarClientes([FromQuery] string termino)
    {
        if (string.IsNullOrEmpty(termino))
        {
            return BadRequest("El término de búsqueda es requerido");
        }

        var clientes = await _context.Clientes
            .Where(c => (c.Nombres.Contains(termino) || 
                        c.Apellidos.Contains(termino) || 
                        c.Telefono!.Contains(termino) ||
                        c.CorreoElectronico!.Contains(termino)) && 
                        c.Activo)
            .Select(c => new
            {
                id = c.Id,
                nombre = $"{c.Nombres} {c.Apellidos}",
                telefono = c.Telefono,
                correoElectronico = c.CorreoElectronico,
                totalCompras = c.Ventas.Count(v => v.Estado == EstadoVenta.Completada)
            })
            .Take(10)
            .ToListAsync();

        return Ok(clientes);
    }

    [HttpGet("{id}/historial-compras")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerHistorialCompras(
        int id, 
        [FromQuery] int pagina = 1, 
        [FromQuery] int tamanoPagina = 10)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound("Cliente no encontrado");
        }

        var compras = await _context.Ventas
            .Include(v => v.DetallesVenta)
            .ThenInclude(dv => dv.Producto)
            .Where(v => v.ClienteId == id && v.Estado == EstadoVenta.Completada)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Select(v => new
            {
                id = v.Id,
                numeroVenta = v.NumeroVenta,
                fecha = v.FechaVenta,
                total = v.Total,
                metodoPago = v.MetodoPago.ToString(),
                estado = v.Estado.ToString(),
                productos = v.DetallesVenta.Select(dv => new
                {
                    nombre = dv.Producto.Nombre,
                    cantidad = dv.Cantidad,
                    precio = dv.PrecioUnitario,
                    total = dv.PrecioTotal
                }).ToList(),
                totalProductos = v.DetallesVenta.Sum(dv => dv.Cantidad)
            })
            .OrderByDescending(v => v.fecha)
            .ToListAsync();

        var totalCompras = await _context.Ventas
            .CountAsync(v => v.ClienteId == id && v.Estado == EstadoVenta.Completada);

        return Ok(new
        {
            cliente = new
            {
                id = cliente.Id,
                nombre = $"{cliente.Nombres} {cliente.Apellidos}"
            },
            compras = compras,
            total = totalCompras,
            pagina = pagina,
            tamanoPagina = tamanoPagina,
            totalPaginas = (int)Math.Ceiling(totalCompras / (double)tamanoPagina)
        });
    }
}

// DTOs para las requests
public class CrearClienteRequest
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? CorreoElectronico { get; set; }
    public string? Direccion { get; set; }
}

public class ActualizarClienteRequest
{
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? CorreoElectronico { get; set; }
    public string? Direccion { get; set; }
    public bool Activo { get; set; } = true;
}