using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Attributes;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/caja")]
[Authorize] // Requiere autenticación
public class CajaController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CajaController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("estado-actual")]
    public async Task<ActionResult<object>> ObtenerEstadoActual()
    {
        var cajaActual = await _context.RegistrosCaja
            .Where(c => c.Abierto)
            .FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return Ok(new
            {
                cajaAbierta = false,
                mensaje = "No hay caja abierta actualmente"
            });
        }

        // Calcular totales del día
        var inicioDelDia = DateTime.Today;
        var finDelDia = DateTime.Today.AddDays(1);

        var ventasDelDia = await _context.Ventas
            .Where(v => v.FechaVenta >= inicioDelDia && v.FechaVenta < finDelDia && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var totalVentasEfectivo = ventasDelDia.Where(v => v.MetodoPago == MetodoPago.Efectivo).Sum(v => v.Total);
        var totalVentasTarjeta = ventasDelDia.Where(v => v.MetodoPago == MetodoPago.Tarjeta).Sum(v => v.Total);
        var totalVentasQR = ventasDelDia.Where(v => v.MetodoPago == MetodoPago.QR).Sum(v => v.Total);
        var totalVentasTransferencia = ventasDelDia.Where(v => v.MetodoPago == MetodoPago.Transferencia).Sum(v => v.Total);

        var ingresos = totalVentasEfectivo; // Solo efectivo afecta la caja física
        var egresos = 0m; // Aquí calcularías egresos de otros movimientos de caja

        return Ok(new
        {
            cajaAbierta = true,
            registro = new
            {
                id = cajaActual.Id,
                montoInicial = cajaActual.MontoInicial,
                montoActual = cajaActual.MontoActual,
                fechaApertura = cajaActual.FechaApertura,
                notasApertura = cajaActual.NotasApertura,
                horasAbierta = DateTime.UtcNow.Subtract(cajaActual.FechaApertura).TotalHours
            },
            resumenDelDia = new
            {
                ingresos = ingresos,
                egresos = egresos,
                totalEsperado = cajaActual.MontoInicial + ingresos - egresos,
                ventas = new
                {
                    total = ventasDelDia.Count,
                    efectivo = new
                    {
                        cantidad = ventasDelDia.Count(v => v.MetodoPago == MetodoPago.Efectivo),
                        monto = totalVentasEfectivo
                    },
                    tarjeta = new
                    {
                        cantidad = ventasDelDia.Count(v => v.MetodoPago == MetodoPago.Tarjeta),
                        monto = totalVentasTarjeta
                    },
                    qr = new
                    {
                        cantidad = ventasDelDia.Count(v => v.MetodoPago == MetodoPago.QR),
                        monto = totalVentasQR
                    },
                    transferencia = new
                    {
                        cantidad = ventasDelDia.Count(v => v.MetodoPago == MetodoPago.Transferencia),
                        monto = totalVentasTransferencia
                    }
                }
            }
        });
    }

    [HttpPost("abrir-caja")]
    public async Task<IActionResult> AbrirCaja([FromBody] AbrirCajaRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verificar que no haya caja abierta
        var cajaAbierta = await _context.RegistrosCaja.AnyAsync(c => c.Abierto);
        if (cajaAbierta)
        {
            return BadRequest("Ya hay una caja abierta. Debe cerrar la caja actual antes de abrir una nueva.");
        }

        var nuevaCaja = new CashRegister
        {
            MontoInicial = request.MontoInicial,
            MontoActual = request.MontoInicial,
            FechaApertura = DateTime.UtcNow,
            NotasApertura = request.Notas,
            Abierto = true
        };

        _context.RegistrosCaja.Add(nuevaCaja);

        // Registrar movimiento inicial
        var movimientoInicial = new CashMovement
        {
            Tipo = TipoMovimiento.MontoInicial,
            Monto = request.MontoInicial,
            Descripcion = "Apertura de caja",
            FechaMovimiento = DateTime.UtcNow,
            Referencia = $"Apertura-{nuevaCaja.Id}"
        };

        _context.MovimientosCaja.Add(movimientoInicial);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Caja abierta exitosamente",
            cajaId = nuevaCaja.Id,
            montoInicial = nuevaCaja.MontoInicial,
            fechaApertura = nuevaCaja.FechaApertura
        });
    }

    [HttpPost("cerrar-caja")]
    [EncargadoOSuperior] // Solo encargado o administrador pueden cerrar caja
    public async Task<IActionResult> CerrarCaja([FromBody] CerrarCajaRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var cajaActual = await _context.RegistrosCaja
            .Where(c => c.Abierto)
            .FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return BadRequest("No hay caja abierta para cerrar");
        }

        cajaActual.MontoCierre = request.MontoFinal;
        cajaActual.FechaCierre = DateTime.UtcNow;
        cajaActual.NotasCierre = request.Notas;
        cajaActual.Abierto = false;

        // Registrar movimiento de cierre
        var movimientoCierre = new CashMovement
        {
            Tipo = TipoMovimiento.Cierre,
            Monto = request.MontoFinal,
            Descripcion = "Cierre de caja",
            FechaMovimiento = DateTime.UtcNow,
            Referencia = $"Cierre-{cajaActual.Id}"
        };

        _context.MovimientosCaja.Add(movimientoCierre);
        await _context.SaveChangesAsync();

        var diferencia = request.MontoFinal - cajaActual.MontoActual;

        return Ok(new
        {
            message = "Caja cerrada exitosamente",
            resumenCierre = new
            {
                montoInicial = cajaActual.MontoInicial,
                montoEsperado = cajaActual.MontoActual,
                montoReal = request.MontoFinal,
                diferencia = diferencia,
                fechaApertura = cajaActual.FechaApertura,
                fechaCierre = cajaActual.FechaCierre,
                tiempoAbierto = cajaActual.FechaCierre.Value.Subtract(cajaActual.FechaApertura).TotalHours
            }
        });
    }

    [HttpGet("movimientos-turno")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerMovimientosTurno([FromQuery] int? registroId = null)
    {
        var cajaActual = registroId.HasValue ? 
            await _context.RegistrosCaja.FindAsync(registroId.Value) :
            await _context.RegistrosCaja.Where(c => c.Abierto).FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return NotFound("No se encontró registro de caja");
        }

        var fechaInicio = cajaActual.FechaApertura;
        var fechaFin = cajaActual.FechaCierre ?? DateTime.UtcNow;

        // Obtener ventas del turno
        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= fechaInicio && v.FechaVenta <= fechaFin && v.Estado == EstadoVenta.Completada)
            .OrderByDescending(v => v.FechaVenta)
            .Select(v => new
            {
                id = v.Id,
                tipo = "Venta",
                numeroVenta = v.NumeroVenta,
                monto = v.MetodoPago == MetodoPago.Efectivo ? v.Total : 0, // Solo efectivo afecta caja
                descripcion = $"Venta #{v.NumeroVenta} - {v.MetodoPago}",
                fecha = v.FechaVenta,
                metodoPago = v.MetodoPago.ToString(),
                icono = v.MetodoPago == MetodoPago.Efectivo ? "↗" : "📱"
            })
            .ToListAsync();

        // Obtener otros movimientos de caja
        var movimientos = await _context.MovimientosCaja
            .Where(m => m.FechaMovimiento >= fechaInicio && m.FechaMovimiento <= fechaFin)
            .OrderByDescending(m => m.FechaMovimiento)
            .ToListAsync();

        var movimientosDto = movimientos.Select(m => new
            {
                id = m.Id,
                tipo = m.Tipo.ToString(),
                numeroVenta = m.Referencia,
                monto = m.Tipo == TipoMovimiento.Egreso ? -m.Monto : m.Monto,
                descripcion = m.Descripcion,
                fecha = m.FechaMovimiento,
                metodoPago = "Efectivo",
                icono = GetIconoMovimiento(m.Tipo)
            })
            .ToList();

        // Combinar y ordenar todos los movimientos
        var todosMovimientos = ventas.Cast<object>().Concat(movimientosDto.Cast<object>())
            .OrderByDescending(m => ((dynamic)m).fecha)
            .Take(50) // Limitar a los últimos 50 movimientos
            .ToList();

        return Ok(new
        {
            registroCaja = new
            {
                id = cajaActual.Id,
                fechaApertura = cajaActual.FechaApertura,
                fechaCierre = cajaActual.FechaCierre,
                abierto = cajaActual.Abierto
            },
            movimientos = todosMovimientos,
            totalMovimientos = todosMovimientos.Count
        });
    }

    [HttpPost("registrar-ingreso")]
    public async Task<IActionResult> RegistrarIngreso([FromBody] RegistrarMovimientoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var cajaActual = await _context.RegistrosCaja
            .Where(c => c.Abierto)
            .FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return BadRequest("No hay caja abierta");
        }

        var movimiento = new CashMovement
        {
            Tipo = TipoMovimiento.Ingreso,
            Monto = request.Monto,
            Descripcion = request.Descripcion,
            FechaMovimiento = DateTime.UtcNow,
            Referencia = request.Referencia
        };

        // Actualizar monto actual de la caja
        cajaActual.MontoActual += request.Monto;

        _context.MovimientosCaja.Add(movimiento);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Ingreso registrado exitosamente",
            montoActualCaja = cajaActual.MontoActual,
            movimiento = new
            {
                id = movimiento.Id,
                tipo = "Ingreso",
                monto = movimiento.Monto,
                descripcion = movimiento.Descripcion,
                fecha = movimiento.FechaMovimiento
            }
        });
    }

    [HttpPost("registrar-egreso")]
    public async Task<IActionResult> RegistrarEgreso([FromBody] RegistrarMovimientoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var cajaActual = await _context.RegistrosCaja
            .Where(c => c.Abierto)
            .FirstOrDefaultAsync();

        if (cajaActual == null)
        {
            return BadRequest("No hay caja abierta");
        }

        if (cajaActual.MontoActual < request.Monto)
        {
            return BadRequest("Monto insuficiente en caja");
        }

        var movimiento = new CashMovement
        {
            Tipo = TipoMovimiento.Egreso,
            Monto = request.Monto,
            Descripcion = request.Descripcion,
            FechaMovimiento = DateTime.UtcNow,
            Referencia = request.Referencia
        };

        // Actualizar monto actual de la caja
        cajaActual.MontoActual -= request.Monto;

        _context.MovimientosCaja.Add(movimiento);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Egreso registrado exitosamente",
            montoActualCaja = cajaActual.MontoActual,
            movimiento = new
            {
                id = movimiento.Id,
                tipo = "Egreso",
                monto = movimiento.Monto,
                descripcion = movimiento.Descripcion,
                fecha = movimiento.FechaMovimiento
            }
        });
    }

    [HttpGet("resumen-financiero")]
    public async Task<ActionResult<object>> ObtenerResumenFinanciero(
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        var inicio = fechaInicio ?? DateTime.Today;
        var fin = fechaFin ?? DateTime.Today.AddDays(1);

        var ventas = await _context.Ventas
            .Where(v => v.FechaVenta >= inicio && v.FechaVenta < fin && v.Estado == EstadoVenta.Completada)
            .ToListAsync();

        var movimientos = await _context.MovimientosCaja
            .Where(m => m.FechaMovimiento >= inicio && m.FechaMovimiento < fin)
            .ToListAsync();

        var totalVentas = ventas.Sum(v => v.Total);
        var ventasEfectivo = ventas.Where(v => v.MetodoPago == MetodoPago.Efectivo).Sum(v => v.Total);
        var ventasTarjeta = ventas.Where(v => v.MetodoPago == MetodoPago.Tarjeta).Sum(v => v.Total);
        var ventasQR = ventas.Where(v => v.MetodoPago == MetodoPago.QR).Sum(v => v.Total);
        var ventasTransferencia = ventas.Where(v => v.MetodoPago == MetodoPago.Transferencia).Sum(v => v.Total);

        var ingresos = movimientos.Where(m => m.Tipo == TipoMovimiento.Ingreso).Sum(m => m.Monto);
        var egresos = movimientos.Where(m => m.Tipo == TipoMovimiento.Egreso).Sum(m => m.Monto);

        return Ok(new
        {
            periodo = new { fechaInicio = inicio, fechaFin = fin.AddDays(-1) },
            ventas = new
            {
                total = totalVentas,
                cantidad = ventas.Count,
                promedio = ventas.Count > 0 ? totalVentas / ventas.Count : 0,
                porMetodo = new
                {
                    efectivo = new { monto = ventasEfectivo, cantidad = ventas.Count(v => v.MetodoPago == MetodoPago.Efectivo) },
                    tarjeta = new { monto = ventasTarjeta, cantidad = ventas.Count(v => v.MetodoPago == MetodoPago.Tarjeta) },
                    qr = new { monto = ventasQR, cantidad = ventas.Count(v => v.MetodoPago == MetodoPago.QR) },
                    transferencia = new { monto = ventasTransferencia, cantidad = ventas.Count(v => v.MetodoPago == MetodoPago.Transferencia) }
                }
            },
            caja = new
            {
                ingresos = ingresos,
                egresos = egresos,
                efectivoVentas = ventasEfectivo,
                totalEfectivo = ingresos + ventasEfectivo - egresos
            }
        });
    }

    private static string GetIconoMovimiento(TipoMovimiento tipo)
    {
        return tipo switch
        {
            TipoMovimiento.Ingreso => "↗",
            TipoMovimiento.Egreso => "↙",
            TipoMovimiento.MontoInicial => "💰",
            TipoMovimiento.Cierre => "🔒",
            _ => "💱"
        };
    }
}

// DTOs para las requests
public class AbrirCajaRequest
{
    public decimal MontoInicial { get; set; }
    public string? Notas { get; set; }
}

public class CerrarCajaRequest
{
    public decimal MontoFinal { get; set; }
    public string? Notas { get; set; }
}

public class RegistrarMovimientoRequest
{
    public decimal Monto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public string? Referencia { get; set; }
}