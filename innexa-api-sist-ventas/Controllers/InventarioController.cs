using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using System.Text.Json;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/inventario")]
[Authorize] // Requiere autenticación
public class InventarioController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InventarioController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("stock-general")]
    public async Task<ActionResult<object>> ObtenerStockGeneral(
        [FromQuery] string? filtro = "todos",
        [FromQuery] string? buscar = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        var query = _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Activo)
            .AsQueryable();

        if (!string.IsNullOrEmpty(buscar))
        {
            query = query.Where(p => p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar));
        }

        switch (filtro?.ToLower())
        {
            case "stock-bajo":
                query = query.Where(p => p.Inventario <= p.InventarioMinimo);
                break;
            case "sin-stock":
                query = query.Where(p => p.Inventario == 0);
                break;
            default: // "todos"
                break;
        }

        var productos = await query
            .OrderBy(p => p.Nombre)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var productosDto = productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                categoria = p.Categoria.Nombre,
                tallas = string.IsNullOrEmpty(p.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Tallas),
                colores = string.IsNullOrEmpty(p.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Colores),
                inventarioActual = p.Inventario,
                inventarioMinimo = p.InventarioMinimo,
                estado = p.Inventario == 0 ? "SinStock" : 
                        (p.Inventario <= p.InventarioMinimo ? "StockBajo" : "OK"),
                precio = p.Precio,
                valorTotal = p.Inventario * p.Precio
            })
            .ToList();

        var total = await query.CountAsync();

        return Ok(new
        {
            productos = productosDto,
            total = total,
            pagina = pagina,
            tamanoPagina = tamanoPagina,
            totalPaginas = (int)Math.Ceiling(total / (double)tamanoPagina)
        });
    }

    [HttpGet("resumen")]
    public async Task<ActionResult<object>> ObtenerResumenInventario()
    {
        var totalSKUs = await _context.Productos.CountAsync(p => p.Activo);
        var unidadesTotales = await _context.Productos.Where(p => p.Activo).SumAsync(p => p.Inventario);
        var productosStockBajo = await _context.Productos.CountAsync(p => p.Activo && p.Inventario <= p.InventarioMinimo);
        var productosSinStock = await _context.Productos.CountAsync(p => p.Activo && p.Inventario == 0);
        var valorTotal = await _context.Productos.Where(p => p.Activo).SumAsync(p => p.Inventario * p.Precio);

        return Ok(new
        {
            totalSKUs = totalSKUs,
            unidadesTotales = unidadesTotales,
            stockBajo = productosStockBajo,
            sinStock = productosSinStock,
            valorTotalInventario = valorTotal,
            alertas = new
            {
                stockBajo = productosStockBajo > 0,
                sinStock = productosSinStock > 0
            }
        });
    }

    [HttpGet("stock-bajo")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerProductosStockBajo()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Activo && p.Inventario <= p.InventarioMinimo)
            .ToListAsync();

        var productosDto = productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                categoria = p.Categoria.Nombre,
                inventarioActual = p.Inventario,
                inventarioMinimo = p.InventarioMinimo,
                diferencia = p.InventarioMinimo - p.Inventario,
                precio = p.Precio,
                tallas = string.IsNullOrEmpty(p.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Tallas),
                colores = string.IsNullOrEmpty(p.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Colores)
            })
            .OrderBy(p => p.inventarioActual)
            .ToList();

        return Ok(productosDto);
    }

    [HttpPost("registrar-ingreso")]
    public async Task<IActionResult> RegistrarIngreso([FromBody] RegistrarIngresoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var producto = await _context.Productos.FindAsync(request.ProductoId);
        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }

        // Actualizar inventario
        producto.Inventario += request.Cantidad;
        producto.FechaActualizacion = DateTime.UtcNow;

        // Registrar movimiento de inventario (esto sería ideal tener una tabla separada)
        // Por ahora solo actualizamos el stock

        await _context.SaveChangesAsync();

        return Ok(new 
        { 
            message = "Ingreso registrado exitosamente",
            nuevoInventario = producto.Inventario,
            movimiento = new
            {
                productoId = producto.Id,
                productoNombre = producto.Nombre,
                tipo = "Ingreso",
                cantidad = request.Cantidad,
                motivo = request.Motivo,
                fecha = DateTime.UtcNow,
                inventarioAnterior = producto.Inventario - request.Cantidad,
                inventarioNuevo = producto.Inventario
            }
        });
    }

    [HttpPost("ajustar-stock")]
    public async Task<IActionResult> AjustarStock([FromBody] AjustarStockRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var producto = await _context.Productos.FindAsync(request.ProductoId);
        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }

        var inventarioAnterior = producto.Inventario;
        var diferencia = request.NuevoInventario - inventarioAnterior;

        // Actualizar inventario
        producto.Inventario = request.NuevoInventario;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new 
        { 
            message = "Stock ajustado exitosamente",
            movimiento = new
            {
                productoId = producto.Id,
                productoNombre = producto.Nombre,
                tipo = diferencia > 0 ? "Ajuste Positivo" : "Ajuste Negativo",
                diferencia = diferencia,
                motivo = request.Motivo,
                fecha = DateTime.UtcNow,
                inventarioAnterior = inventarioAnterior,
                inventarioNuevo = producto.Inventario
            }
        });
    }

    [HttpGet("movimientos")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerMovimientos(
        [FromQuery] int? productoId = null,
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        // En una implementación real, tendrías una tabla de MovimientosInventario
        // Por ahora, simularemos algunos movimientos basados en las ventas
        var ventas = _context.DetallesVenta
            .Include(dv => dv.Producto)
            .Include(dv => dv.Venta)
            .AsQueryable();

        if (productoId.HasValue)
        {
            ventas = ventas.Where(dv => dv.ProductoId == productoId.Value);
        }

        if (fechaInicio.HasValue)
        {
            ventas = ventas.Where(dv => dv.Venta.FechaVenta >= fechaInicio.Value);
        }

        if (fechaFin.HasValue)
        {
            ventas = ventas.Where(dv => dv.Venta.FechaVenta <= fechaFin.Value);
        }

        var movimientos = await ventas
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Select(dv => new
            {
                id = dv.Id,
                fecha = dv.Venta.FechaVenta,
                tipo = "Venta",
                producto = new
                {
                    id = dv.Producto.Id,
                    codigo = dv.Producto.Codigo,
                    nombre = dv.Producto.Nombre
                },
                cantidad = -dv.Cantidad, // Negativo porque es una salida
                motivo = $"Venta #{dv.Venta.NumeroVenta}",
                referencia = dv.Venta.NumeroVenta
            })
            .OrderByDescending(m => m.fecha)
            .ToListAsync();

        return Ok(movimientos);
    }
}

// DTOs para las requests
public class RegistrarIngresoRequest
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}

public class AjustarStockRequest
{
    public int ProductoId { get; set; }
    public int NuevoInventario { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
}