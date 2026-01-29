using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Attributes;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/reportes")]
[Authorize] // Requiere autenticación
[EncargadoOSuperior] // Solo encargados y administradores
public class ReportesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReportesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("ventas")]
    [EncargadoOSuperior] // Solo encargado o administrador pueden ver reportes de ventas
    public async Task<ActionResult<object>> ObtenerReporteVentas(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        var inicio = fechaInicio ?? DateTime.Today.AddDays(-30);
        var fin = fechaFin ?? DateTime.Today.AddDays(1);

        var ventas = await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.DetallesVenta)
            .ThenInclude(dv => dv.Producto)
            .Where(v => v.FechaVenta >= inicio && v.FechaVenta < fin && v.Estado == EstadoVenta.Completada)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();

        var totalVentas = ventas.Count;
        var ingresosTotales = ventas.Sum(v => v.Total);
        var ticketPromedio = totalVentas > 0 ? ingresosTotales / totalVentas : 0;
        var promedioDelDia = ingresosTotales / Math.Max(1, (fin.Date - inicio.Date).Days);

        var ventasPorMetodoPago = ventas
            .GroupBy(v => v.MetodoPago)
            .Select(g => new
            {
                metodoPago = g.Key.ToString(),
                cantidad = g.Count(),
                monto = g.Sum(v => v.Total),
                porcentaje = ingresosTotales > 0 ? (g.Sum(v => v.Total) / ingresosTotales) * 100 : 0
            })
            .ToList();

        var ventasPorDia = ventas
            .GroupBy(v => v.FechaVenta.Date)
            .Select(g => new
            {
                fecha = g.Key,
                cantidad = g.Count(),
                efectivo = g.Where(v => v.MetodoPago == MetodoPago.Efectivo).Sum(v => v.Total),
                tarjeta = g.Where(v => v.MetodoPago == MetodoPago.Tarjeta).Sum(v => v.Total),
                qr = g.Where(v => v.MetodoPago == MetodoPago.QR).Sum(v => v.Total),
                transferencia = g.Where(v => v.MetodoPago == MetodoPago.Transferencia).Sum(v => v.Total),
                total = g.Sum(v => v.Total)
            })
            .OrderBy(x => x.fecha)
            .ToList();

        return Ok(new
        {
            periodo = new { fechaInicio = inicio, fechaFin = fin.AddDays(-1) },
            resumen = new
            {
                totalVentas = totalVentas,
                ingresosTotales = ingresosTotales,
                ticketPromedio = ticketPromedio,
                promedioPorDia = promedioDelDia
            },
            metodosPago = new
            {
                efectivo = ventasPorMetodoPago.FirstOrDefault(x => x.metodoPago == "Efectivo")?.monto ?? 0,
                tarjeta = ventasPorMetodoPago.FirstOrDefault(x => x.metodoPago == "Tarjeta")?.monto ?? 0,
                qr = ventasPorMetodoPago.FirstOrDefault(x => x.metodoPago == "QR")?.monto ?? 0,
                transferencia = ventasPorMetodoPago.FirstOrDefault(x => x.metodoPago == "Transferencia")?.monto ?? 0,
                porcentajes = ventasPorMetodoPago
            },
            ventasPorDia = ventasPorDia,
            ventas = ventas.Select(v => new
            {
                id = v.Id,
                numeroVenta = v.NumeroVenta,
                fecha = v.FechaVenta,
                cliente = v.Cliente != null ? $"{v.Cliente.Nombres} {v.Cliente.Apellidos}" : "Cliente General",
                total = v.Total,
                metodoPago = v.MetodoPago.ToString(),
                productos = v.DetallesVenta.Count,
                unidades = v.DetallesVenta.Sum(dv => dv.Cantidad)
            }).Take(100).ToList() // Limitar a las últimas 100 ventas
        });
    }

    [HttpGet("productos")]
    public async Task<ActionResult<object>> ObtenerReporteProductos(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        var inicio = fechaInicio ?? DateTime.Today.AddDays(-30);
        var fin = fechaFin ?? DateTime.Today.AddDays(1);

        var detallesVenta = await _context.DetallesVenta
            .Include(dv => dv.Producto)
            .ThenInclude(p => p.Categoria)
            .Include(dv => dv.Venta)
            .Where(dv => dv.Venta.FechaVenta >= inicio && 
                        dv.Venta.FechaVenta < fin && 
                        dv.Venta.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var productosMasVendidos = detallesVenta
            .GroupBy(dv => new { dv.ProductoId, dv.Producto.Nombre, dv.Producto.Codigo })
            .Select(g => new
            {
                productoId = g.Key.ProductoId,
                nombre = g.Key.Nombre,
                codigo = g.Key.Codigo,
                cantidadVendida = g.Sum(x => x.Cantidad),
                totalVentas = g.Count(),
                ingresoTotal = g.Sum(x => x.PrecioTotal)
            })
            .OrderByDescending(x => x.cantidadVendida)
            .Take(20)
            .ToList();

        var ventasPorCategoria = detallesVenta
            .GroupBy(dv => new { dv.Producto.CategoriaId, dv.Producto.Categoria.Nombre })
            .Select(g => new
            {
                categoriaId = g.Key.CategoriaId,
                categoria = g.Key.Nombre,
                cantidadVendida = g.Sum(x => x.Cantidad),
                totalVentas = g.Count(),
                ingresoTotal = g.Sum(x => x.PrecioTotal)
            })
            .OrderByDescending(x => x.ingresoTotal)
            .ToList();

        return Ok(new
        {
            periodo = new { fechaInicio = inicio, fechaFin = fin.AddDays(-1) },
            productosMasVendidos = productosMasVendidos,
            ventasPorCategoria = ventasPorCategoria,
            resumen = new
            {
                totalProductosVendidos = detallesVenta.Sum(dv => dv.Cantidad),
                totalTransacciones = detallesVenta.Select(dv => dv.VentaId).Distinct().Count(),
                ingresoTotal = detallesVenta.Sum(dv => dv.PrecioTotal)
            }
        });
    }

    [HttpGet("inventario")]
    public async Task<ActionResult<object>> ObtenerReporteInventario()
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Activo)
            .ToListAsync();

        var stockGeneral = productos.Select(p => new
        {
            id = p.Id,
            codigo = p.Codigo,
            nombre = p.Nombre,
            categoria = p.Categoria.Nombre,
            inventarioActual = p.Inventario,
            inventarioMinimo = p.InventarioMinimo,
            precio = p.Precio,
            valorInventario = p.Inventario * p.Precio,
            estado = p.Inventario == 0 ? "SinStock" : 
                    (p.Inventario <= p.InventarioMinimo ? "StockBajo" : "OK")
        }).ToList();

        var resumen = new
        {
            totalProductos = productos.Count,
            unidadesTotales = productos.Sum(p => p.Inventario),
            valorTotalInventario = productos.Sum(p => p.Inventario * p.Precio),
            productosStockBajo = productos.Count(p => p.Inventario <= p.InventarioMinimo),
            productosSinStock = productos.Count(p => p.Inventario == 0),
            promedioValorPorProducto = productos.Count > 0 ? productos.Average(p => p.Precio) : 0
        };

        var stockPorCategoria = productos
            .GroupBy(p => new { p.CategoriaId, p.Categoria.Nombre })
            .Select(g => new
            {
                categoria = g.Key.Nombre,
                totalProductos = g.Count(),
                unidadesTotales = g.Sum(p => p.Inventario),
                valorTotal = g.Sum(p => p.Inventario * p.Precio),
                stockBajo = g.Count(p => p.Inventario <= p.InventarioMinimo)
            })
            .OrderByDescending(x => x.valorTotal)
            .ToList();

        return Ok(new
        {
            resumen = resumen,
            stockPorCategoria = stockPorCategoria,
            productos = stockGeneral.OrderBy(p => p.nombre)
        });
    }

    [HttpGet("metricas-periodo")]
    public async Task<ActionResult<object>> ObtenerMetricasPeriodo(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        var inicio = fechaInicio ?? DateTime.Today.AddDays(-30);
        var fin = fechaFin ?? DateTime.Today.AddDays(1);

        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= inicio && v.FechaVenta < fin && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var clientes = await _context.Clientes
            .Include(c => c.Ventas)
            .Where(c => c.Ventas.Any(v => v.FechaVenta >= inicio && v.FechaVenta < fin && v.Estado == EstadoVenta.Completada))
            .ToListAsync();

        var totalVentas = ventas.Count;
        var ingresosTotales = ventas.Sum(v => v.Total);
        var ticketPromedio = totalVentas > 0 ? ingresosTotales / totalVentas : 0;
        var clientesActivos = clientes.Count;

        var crecimiento = new
        {
            ventasDiarias = Math.Round((decimal)totalVentas / Math.Max(1, (fin.Date - inicio.Date).Days), 2),
            ingresosDiarios = Math.Round(ingresosTotales / Math.Max(1, (fin.Date - inicio.Date).Days), 2),
            clientesRecurrentes = clientes.Count(c => c.Ventas.Count(v => v.FechaVenta >= inicio && v.FechaVenta < fin && v.Estado == EstadoVenta.Completada) > 1)
        };

        return Ok(new
        {
            periodo = new { fechaInicio = inicio, fechaFin = fin.AddDays(-1) },
            metricas = new
            {
                totalVentas = totalVentas,
                ingresosTotales = ingresosTotales,
                ticketPromedio = ticketPromedio,
                clientesActivos = clientesActivos
            },
            crecimiento = crecimiento,
            comparacion = new
            {
                ventasPorDia = crecimiento.ventasDiarias,
                ingresosPorDia = crecimiento.ingresosDiarios,
                tasaRecurrencia = clientesActivos > 0 ? Math.Round(((decimal)crecimiento.clientesRecurrentes / clientesActivos) * 100, 2) : 0m
            }
        });
    }
}