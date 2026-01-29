using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace innexa_api_sist_ventas.Attributes;

/// <summary>
/// Atributo para requerir permisos específicos
/// </summary>
public class RequierePermisoAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _permisos;

    public RequierePermisoAttribute(params string[] permisos)
    {
        _permisos = permisos;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "Token de autorización requerido" });
            return;
        }

        var userPermissions = user.FindAll("permission").Select(c => c.Value).ToList();
        var hasPermission = _permisos.Any(permiso => userPermissions.Contains(permiso));

        if (!hasPermission)
        {
            context.Result = new UnauthorizedObjectResult(new 
            { 
                mensaje = "No tienes permisos suficientes para acceder a este recurso",
                permisosRequeridos = _permisos,
                tusPermisos = userPermissions
            });
        }
    }
}

/// <summary>
/// Atributo para requerir un rol específico
/// </summary>
public class RequiereRolAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _roles;

    public RequiereRolAttribute(params string[] roles)
    {
        _roles = roles;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        if (!user.Identity?.IsAuthenticated ?? true)
        {
            context.Result = new UnauthorizedObjectResult(new { mensaje = "Token de autorización requerido" });
            return;
        }

        var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
        var hasRole = _roles.Contains(userRole);

        if (!hasRole)
        {
            context.Result = new UnauthorizedObjectResult(new 
            { 
                mensaje = "Tu rol no tiene acceso a este recurso",
                rolRequerido = _roles,
                tuRol = userRole
            });
        }
    }
}

/// <summary>
/// Atributo para permitir solo al administrador
/// </summary>
public class SoloAdministradorAttribute : RequiereRolAttribute
{
    public SoloAdministradorAttribute() : base("Administrador") { }
}

/// <summary>
/// Atributo para permitir administradores y encargados
/// </summary>
public class EncargadoOSuperiorAttribute : RequiereRolAttribute
{
    public EncargadoOSuperiorAttribute() : base("Administrador", "Encargado") { }
}