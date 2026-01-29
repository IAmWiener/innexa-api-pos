using System.ComponentModel.DataAnnotations;

namespace innexa_api_sist_ventas.Models.Entities;

public class DatosTienda
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string NombreTienda { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Direccion { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string RUC { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string CorreoElectronico { get; set; } = string.Empty;

    public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
}