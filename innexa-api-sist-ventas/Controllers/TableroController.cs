using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using System.Globalization;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/tablero")]
[Authorize] // Requiere autenticación
public class TableroController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TableroController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("resumen-general")]
    public async Task<ActionResult<object>> ObtenerResumenGeneral()
    {
        var hoy = DateTime.Today;
        var inicioDelMes = new DateTime(hoy.Year, hoy.Month, 1);

        // Ventas de hoy
        var ventasHoy = await _context.Ventas
            .Where(v => v.FechaVenta.Date == hoy && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        // Ventas del mes
        var ventasDelMes = await _context.Ventas
            .Where(v => v.FechaVenta >= inicioDelMes && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        // Productos con stock bajo
        var productosStockBajo = await _context.Productos
            .Where(p => p.Activo && p.Inventario <= p.InventarioMinimo)
            .CountAsync();

        // Clientes activos (con compras en los últimos 30 días)
        var clientesActivos = await _context.Clientes
            .Where(c => c.Activo && c.Ventas.Any(v => v.FechaVenta >= hoy.AddDays(-30) && v.Estado == EstadoVenta.Completada))
            .CountAsync();

        var resumen = new
        {
            ventasHoy = new
            {
                cantidad = ventasHoy.Count,
                total = ventasHoy.Sum(v => v.Total)
            },
            ventasMes = new
            {
                cantidad = ventasDelMes.Count,
                total = ventasDelMes.Sum(v => v.Total),
                promedioDiario = ventasDelMes.Sum(v => v.Total) / Math.Max(1, hoy.Day)
            },
            inventario = new
            {
                productosStockBajo = productosStockBajo,
                alertaStockBajo = productosStockBajo > 0
            },
            clientes = new
            {
                activos = clientesActivos
            }
        };

        return Ok(resumen);
    }

    [HttpGet("metricas-ventas")]
    public async Task<ActionResult<object>> ObtenerMetricasVentas(
        [FromQuery] int dias = 7)
    {
        var fechaInicio = DateTime.Today.AddDays(-dias);
        var fechaFin = DateTime.Today.AddDays(1);

        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= fechaInicio && v.FechaVenta < fechaFin && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var totalVentas = ventas.Count;
        var ingresosTotales = ventas.Sum(v => v.Total);
        var ticketPromedio = totalVentas > 0 ? ingresosTotales / totalVentas : 0;
        var promedioPorDia = ingresosTotales / Math.Max(1, dias);

        var metodosPago = ventas
            .GroupBy(v => v.MetodoPago)
            .Select(g => new
            {
                metodo = g.Key.ToString(),
                cantidad = g.Count(),
                monto = g.Sum(v => v.Total),
                porcentaje = ingresosTotales > 0 ? Math.Round((g.Sum(v => v.Total) / ingresosTotales) * 100, 1) : 0
            })
            .ToList();

        var ventasPorDia = ventas
            .GroupBy(v => v.FechaVenta.Date)
            .Select(g => new
            {
                fecha = g.Key,
                cantidad = g.Count(),
                total = g.Sum(v => v.Total)
            })
            .OrderBy(x => x.fecha)
            .ToList();

        return Ok(new
        {
            periodo = new { dias = dias, fechaInicio = fechaInicio, fechaFin = fechaFin.AddDays(-1) },
            metricas = new
            {
                totalVentas = totalVentas,
                ingresosTotales = ingresosTotales,
                ticketPromedio = ticketPromedio,
                promedioPorDia = promedioPorDia
            },
            metodosPago = new
            {
                efectivo = metodosPago.FirstOrDefault(x => x.metodo == "Efectivo") ?? new { metodo = "Efectivo", cantidad = 0, monto = 0m, porcentaje = 0m },
                tarjeta = metodosPago.FirstOrDefault(x => x.metodo == "Tarjeta") ?? new { metodo = "Tarjeta", cantidad = 0, monto = 0m, porcentaje = 0m },
                qr = metodosPago.FirstOrDefault(x => x.metodo == "QR") ?? new { metodo = "QR", cantidad = 0, monto = 0m, porcentaje = 0m },
                transferencia = metodosPago.FirstOrDefault(x => x.metodo == "Transferencia") ?? new { metodo = "Transferencia", cantidad = 0, monto = 0m, porcentaje = 0m },
                desglose = metodosPago
            },
            ventasPorDia = ventasPorDia
        });
    }

    [HttpGet("productos-mas-vendidos")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerProductosMasVendidos(
        [FromQuery] int dias = 30,
        [FromQuery] int limite = 10)
    {
        var fechaInicio = DateTime.Today.AddDays(-dias);

        var productos = await _context.DetallesVenta
            .Include(dv => dv.Producto)
            .ThenInclude(p => p.Categoria)
            .Include(dv => dv.Venta)
            .Where(dv => dv.Venta.FechaVenta >= fechaInicio && dv.Venta.Estado == EstadoVenta.Completada)
            .GroupBy(dv => new { 
                dv.ProductoId, 
                dv.Producto.Nombre, 
                dv.Producto.Codigo, 
                Categoria = dv.Producto.Categoria.Nombre 
            })
            .Select(g => new
            {
                productoId = g.Key.ProductoId,
                nombre = g.Key.Nombre,
                codigo = g.Key.Codigo,
                categoria = g.Key.Categoria,
                cantidadVendida = g.Sum(x => x.Cantidad),
                totalVentas = g.Count(),
                ingresoTotal = g.Sum(x => x.PrecioTotal),
                precioPromedio = g.Average(x => x.PrecioUnitario)
            })
            .OrderByDescending(x => x.cantidadVendida)
            .Take(limite)
            .ToListAsync();

        return Ok(productos);
    }

    [HttpGet("ventas-por-periodo")]
    public async Task<ActionResult<object>> ObtenerVentasPorPeriodo(
        [FromQuery] string periodo = "semana") // "dia", "semana", "mes"
    {
        DateTime fechaInicio;

        switch (periodo.ToLower())
        {
            case "dia":
                fechaInicio = DateTime.Today.AddDays(-7);
                break;
            case "mes":
                fechaInicio = DateTime.Today.AddMonths(-6);
                break;
            default: // semana
                fechaInicio = DateTime.Today.AddDays(-28); // 4 semanas
                break;
        }

        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= fechaInicio && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var datos = periodo.ToLower() switch
        {
            "dia" => ventas
                .GroupBy(v => v.FechaVenta.Date)
                .Select(g => new
                {
                    periodo = g.Key.ToString("dd/MM"),
                    fecha = g.Key,
                    cantidad = g.Count(),
                    total = g.Sum(v => v.Total)
                })
                .OrderBy(x => x.fecha),
            
            "semana" => ventas
                .GroupBy(v => CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(v.FechaVenta, CalendarWeekRule.FirstDay, DayOfWeek.Monday))
                .Select(g => new
                {
                    periodo = $"Semana {g.Key}",
                    fecha = g.Min(v => v.FechaVenta).Date,
                    cantidad = g.Count(),
                    total = g.Sum(v => v.Total)
                })
                .OrderBy(x => x.fecha),
            
            _ => ventas // mes
                .GroupBy(v => new { v.FechaVenta.Year, v.FechaVenta.Month })
                .Select(g => new
                {
                    periodo = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    fecha = new DateTime(g.Key.Year, g.Key.Month, 1),
                    cantidad = g.Count(),
                    total = g.Sum(v => v.Total)
                })
                .OrderBy(x => x.fecha)
        };

        return Ok(new
        {
            periodo = periodo,
            datos = datos.ToList()
        });
    }
}