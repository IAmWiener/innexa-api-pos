using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace innexa_api_sist_ventas.Models.Entities;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descripcion { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Precio { get; set; }

    public int Inventario { get; set; } = 0;

    public int InventarioMinimo { get; set; } = 0;

    [Required]
    public int CategoriaId { get; set; }

    public string Tallas { get; set; } = string.Empty; // JSON string: ["S", "M", "L", "XL"]

    public string Colores { get; set; } = string.Empty; // JSON string: ["Rojo", "Azul", "Blanco"]

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [ForeignKey("CategoriaId")]
    public virtual Category Categoria { get; set; } = null!;
    
    public virtual ICollection<SaleItem> DetallesVenta { get; set; } = new List<SaleItem>();
}