using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using System.Text.Json;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/punto-venta")]
[Authorize] // Requiere autenticación
public class PuntoVentaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PuntoVentaController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("nueva-venta")]
    public async Task<ActionResult<object>> CrearNuevaVenta([FromBody] CrearVentaRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Validar que hay productos en la venta
        if (request.Productos == null || !request.Productos.Any())
        {
            return BadRequest("La venta debe tener al menos un producto");
        }

        // Validar stock disponible
        foreach (var item in request.Productos)
        {
            var producto = await _context.Productos.FindAsync(item.ProductoId);
            if (producto == null)
            {
                return BadRequest($"Producto con ID {item.ProductoId} no encontrado");
            }

            if (producto.Inventario < item.Cantidad)
            {
                return BadRequest($"Stock insuficiente para {producto.Nombre}. Stock disponible: {producto.Inventario}");
            }
        }

        // Generar número de venta
        var ultimaVenta = await _context.Ventas
            .OrderByDescending(v => v.Id)
            .FirstOrDefaultAsync();
        
        var numeroVenta = (ultimaVenta?.Id + 1 ?? 1).ToString("D3");

        // Calcular totales
        decimal subtotal = 0;
        var detallesVenta = new List<SaleItem>();

        foreach (var item in request.Productos)
        {
            var producto = await _context.Productos.FindAsync(item.ProductoId);
            var precioUnitario = item.PrecioUnitario ?? producto!.Precio;
            var precioTotal = item.Cantidad * precioUnitario;

            subtotal += precioTotal;

            detallesVenta.Add(new SaleItem
            {
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = precioUnitario,
                PrecioTotal = precioTotal,
                TallaSeleccionada = item.TallaSeleccionada,
                ColorSeleccionado = item.ColorSeleccionado
            });
        }

        var montoDescuento = subtotal * (request.PorcentajeDescuento / 100);
        var baseImponible = subtotal - montoDescuento;
        var montoImpuesto = baseImponible * 0.18m; // 18% IGV en Perú
        var total = baseImponible + montoImpuesto;

        var cambio = Math.Max(0, request.MontoRecibido - total);

        // Crear la venta
        var venta = new Sale
        {
            NumeroVenta = numeroVenta,
            ClienteId = request.ClienteId,
            Subtotal = subtotal,
            PorcentajeDescuento = request.PorcentajeDescuento,
            MontoDescuento = montoDescuento,
            MontoImpuesto = montoImpuesto,
            Total = total,
            MetodoPago = request.MetodoPago,
            Estado = EstadoVenta.Completada,
            MontoRecibido = request.MontoRecibido,
            Cambio = cambio,
            FechaVenta = DateTime.UtcNow,
            Notas = request.Notas,
            DetallesVenta = detallesVenta
        };

        _context.Ventas.Add(venta);

        // Actualizar stock de productos
        foreach (var item in request.Productos)
        {
            var producto = await _context.Productos.FindAsync(item.ProductoId);
            producto!.Inventario -= item.Cantidad;
            producto.FechaActualizacion = DateTime.UtcNow;
        }

        // Registrar movimiento de caja si es efectivo
        if (request.MetodoPago == MetodoPago.Efectivo)
        {
            var cajaActual = await _context.RegistrosCaja
                .Where(c => c.Abierto)
                .FirstOrDefaultAsync();

            if (cajaActual != null)
            {
                cajaActual.MontoActual += total;

                var movimientoCaja = new CashMovement
                {
                    Tipo = TipoMovimiento.Venta,
                    Monto = total,
                    Descripcion = $"Venta #{numeroVenta}",
                    VentaId = venta.Id,
                    FechaMovimiento = DateTime.UtcNow,
                    Referencia = numeroVenta
                };

                _context.MovimientosCaja.Add(movimientoCaja);
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Venta creada exitosamente",
            venta = new
            {
                id = venta.Id,
                numeroVenta = venta.NumeroVenta,
                total = venta.Total,
                cambio = venta.Cambio,
                metodoPago = venta.MetodoPago.ToString(),
                fecha = venta.FechaVenta,
                productos = detallesVenta.Select(dv => new
                {
                    productoId = dv.ProductoId,
                    cantidad = dv.Cantidad,
                    precioUnitario = dv.PrecioUnitario,
                    precioTotal = dv.PrecioTotal
                })
            }
        });
    }

    [HttpGet("productos-disponibles")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerProductosDisponibles(
        [FromQuery] string? buscar = null,
        [FromQuery] int? categoriaId = null)
    {
        var query = _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Activo && p.Inventario > 0)
            .AsQueryable();

        if (!string.IsNullOrEmpty(buscar))
        {
            query = query.Where(p => p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.CategoriaId == categoriaId.Value);
        }

        var productos = await query
            .ToListAsync();

        var productosDto = productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                descripcion = p.Descripcion,
                precio = p.Precio,
                inventario = p.Inventario,
                categoria = new
                {
                    id = p.Categoria.Id,
                    nombre = p.Categoria.Nombre
                },
                tallas = string.IsNullOrEmpty(p.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Tallas),
                colores = string.IsNullOrEmpty(p.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Colores),
                stockBajo = p.Inventario <= p.InventarioMinimo
            })
            .OrderBy(p => p.nombre)
            .ToList();

        return Ok(productosDto);
    }

    [HttpPost("procesar-pago")]
    public async Task<ActionResult<object>> ProcesarPago([FromBody] ProcesarPagoRequest request)
    {
        var venta = await _context.Ventas
            .Include(v => v.DetallesVenta)
            .ThenInclude(dv => dv.Producto)
            .FirstOrDefaultAsync(v => v.Id == request.VentaId);

        if (venta == null)
        {
            return NotFound("Venta no encontrada");
        }

        if (venta.Estado == EstadoVenta.Completada)
        {
            return BadRequest("La venta ya está completada");
        }

        var cambio = Math.Max(0, request.MontoRecibido - venta.Total);

        venta.MontoRecibido = request.MontoRecibido;
        venta.Cambio = cambio;
        venta.Estado = EstadoVenta.Completada;
        venta.MetodoPago = request.MetodoPago;

        // Si es efectivo, actualizar caja
        if (request.MetodoPago == MetodoPago.Efectivo)
        {
            var cajaActual = await _context.RegistrosCaja
                .Where(c => c.Abierto)
                .FirstOrDefaultAsync();

            if (cajaActual != null)
            {
                cajaActual.MontoActual += venta.Total;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Pago procesado exitosamente",
            venta = new
            {
                id = venta.Id,
                numeroVenta = venta.NumeroVenta,
                total = venta.Total,
                montoRecibido = venta.MontoRecibido,
                cambio = venta.Cambio,
                metodoPago = venta.MetodoPago.ToString()
            }
        });
    }

    [HttpGet("ultimas-ventas")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerUltimasVentas([FromQuery] int limite = 10)
    {
        var ventas = await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.DetallesVenta)
            .ThenInclude(dv => dv.Producto)
            .Where(v => v.Estado == EstadoVenta.Completada)
            .OrderByDescending(v => v.FechaVenta)
            .Take(limite)
            .Select(v => new
            {
                id = v.Id,
                numeroVenta = v.NumeroVenta,
                fecha = v.FechaVenta,
                cliente = v.Cliente != null ? $"{v.Cliente.Nombres} {v.Cliente.Apellidos}" : "Cliente General",
                total = v.Total,
                metodoPago = v.MetodoPago.ToString(),
                productos = v.DetallesVenta.Select(dv => new
                {
                    nombre = dv.Producto.Nombre,
                    cantidad = dv.Cantidad,
                    precio = dv.PrecioUnitario
                }).ToList(),
                totalProductos = v.DetallesVenta.Sum(dv => dv.Cantidad)
            })
            .ToListAsync();

        return Ok(ventas);
    }

    [HttpGet("estado-caja")]
    public async Task<ActionResult<object>> ObtenerEstadoCaja()
    {
        var cajaActual = await _context.RegistrosCaja
            .Where(c => c.Abierto)
            .FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return Ok(new
            {
                cajaAbierta = false,
                mensaje = "No hay caja abierta. Es necesario abrir caja para realizar ventas."
            });
        }

        return Ok(new
        {
            cajaAbierta = true,
            caja = new
            {
                id = cajaActual.Id,
                montoInicial = cajaActual.MontoInicial,
                montoActual = cajaActual.MontoActual,
                fechaApertura = cajaActual.FechaApertura
            }
        });
    }
}

// DTOs para las requests
public class CrearVentaRequest
{
    public int? ClienteId { get; set; }
    public decimal PorcentajeDescuento { get; set; } = 0;
    public MetodoPago MetodoPago { get; set; }
    public decimal MontoRecibido { get; set; }
    public string? Notas { get; set; }
    public List<ProductoVentaRequest> Productos { get; set; } = new();
}

public class ProductoVentaRequest
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal? PrecioUnitario { get; set; } // Si no se especifica, usa el precio del producto
    public string? TallaSeleccionada { get; set; }
    public string? ColorSeleccionado { get; set; }
}

public class ProcesarPagoRequest
{
    public int VentaId { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public decimal MontoRecibido { get; set; }
}