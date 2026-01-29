using System.ComponentModel.DataAnnotations;

namespace innexa_api_sist_ventas.Models.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombres { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(100)]
    public string? CorreoElectronico { get; set; }

    [StringLength(500)]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Sale> Ventas { get; set; } = new List<Sale>();
}