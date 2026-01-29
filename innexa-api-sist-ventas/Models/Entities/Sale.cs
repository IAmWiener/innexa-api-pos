using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace innexa_api_sist_ventas.Models.Entities;

public enum MetodoPago
{
    Efectivo = 1,
    Tarjeta = 2,
    QR = 3,
    Transferencia = 4
}

public enum EstadoVenta
{
    Pendiente = 1,
    Completada = 2,
    Cancelada = 3
}

public class Sale
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string NumeroVenta { get; set; } = string.Empty; // Venta #001, #002, etc.

    public int? ClienteId { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Subtotal { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal PorcentajeDescuento { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoDescuento { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoImpuesto { get; set; } = 0; // IVA 16%

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [Required]
    public MetodoPago MetodoPago { get; set; }

    [Required]
    public EstadoVenta Estado { get; set; } = EstadoVenta.Completada;

    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoRecibido { get; set; } = 0;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Cambio { get; set; } = 0;

    public DateTime FechaVenta { get; set; } = DateTime.UtcNow;

    [StringLength(500)]
    public string? Notas { get; set; }

    // Navigation properties
    [ForeignKey("ClienteId")]
    public virtual Customer? Cliente { get; set; }
    
    public virtual ICollection<SaleItem> DetallesVenta { get; set; } = new List<SaleItem>();
}