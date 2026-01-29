using System.ComponentModel.DataAnnotations;

namespace innexa_api_sist_ventas.Models.Entities;

public enum RolUsuario
{
    Administrador = 1,
    Encargado = 2, // Cambiado de "Supervisor" a "Encargado" para coincidir con Figma
    Cajero = 3
}

public class Usuario
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string NombreUsuario { get; set; } = string.Empty; // Para login compatible con Figma

    [Required]
    [StringLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string CorreoElectronico { get; set; } = string.Empty;

    [Required]
    [StringLength(256)]
    public string ContrasenaHash { get; set; } = string.Empty;

    [Required]
    public RolUsuario Rol { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public DateTime? UltimoAcceso { get; set; }
}