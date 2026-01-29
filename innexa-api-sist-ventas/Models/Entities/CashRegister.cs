using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace innexa_api_sist_ventas.Models.Entities;

public class CashRegister
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoInicial { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal MontoActual { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? MontoCierre { get; set; }

    [Required]
    public DateTime FechaApertura { get; set; } = DateTime.UtcNow;

    public DateTime? FechaCierre { get; set; }

    public bool Abierto { get; set; } = true;

    [StringLength(500)]
    public string? NotasApertura { get; set; }

    [StringLength(500)]
    public string? NotasCierre { get; set; }
}