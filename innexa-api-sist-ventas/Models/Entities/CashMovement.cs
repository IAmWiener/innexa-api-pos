using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace innexa_api_sist_ventas.Models.Entities;

public enum TipoMovimiento
{
    Venta = 1,
    Ingreso = 2,
    Egreso = 3,
    MontoInicial = 4,
    Cierre = 5
}

public class CashMovement
{
    [Key]
    public int Id { get; set; }

    [Required]
    public TipoMovimiento Tipo { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Monto { get; set; }

    [StringLength(500)]
    public string? Descripcion { get; set; }

    public int? VentaId { get; set; } // Solo si es movimiento de venta

    [Required]
    public DateTime FechaMovimiento { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? Referencia { get; set; }

    // Navigation properties
    [ForeignKey("VentaId")]
    public virtual Sale? Venta { get; set; }
}