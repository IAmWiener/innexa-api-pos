using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace innexa_api_sist_ventas.Models.Entities;

public class SaleItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int VentaId { get; set; }

    [Required]
    public int ProductoId { get; set; }

    [Required]
    public int Cantidad { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioUnitario { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecioTotal { get; set; }

    [StringLength(20)]
    public string? TallaSeleccionada { get; set; }

    [StringLength(50)]
    public string? ColorSeleccionado { get; set; }

    // Navigation properties
    [ForeignKey("VentaId")]
    public virtual Sale Venta { get; set; } = null!;

    [ForeignKey("ProductoId")]
    public virtual Product Producto { get; set; } = null!;
}