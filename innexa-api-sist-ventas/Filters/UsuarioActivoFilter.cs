using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using innexa_api_sist_ventas.Data;

namespace innexa_api_sist_ventas.Filters;

public class UsuarioActivoFilter : IAsyncAuthorizationFilter
{
    private readonly ApplicationDbContext _context;

    public UsuarioActivoFilter(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        // Si el endpoint permite acceso anónimo, omitir validación
        if (context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any())
        {
            return;
        }

        var user = context.HttpContext.User;
        
        // Si no está autenticado, permitir que [Authorize] se encargue
        if (!user.Identity?.IsAuthenticated == true)
        {
            return;
        }

        var userIdClaim = user.FindFirst("sub") ?? user.FindFirst(ClaimTypes.NameIdentifier);
        
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Token inválido" });
            return;
        }

        var usuario = await _context.Usuarios
            .Where(u => u.Id == userId)
            .Select(u => new { u.Id, u.Activo })
            .FirstOrDefaultAsync();

        if (usuario == null)
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Usuario no encontrado" });
            return;
        }

        if (!usuario.Activo)
        {
            context.Result = new UnauthorizedObjectResult(new { message = "Usuario inactivo" });
            return;
        }
    }
}

/// <summary>
/// Atributo para validar que el usuario esté activo
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequiereUsuarioActivoAttribute : Attribute, IFilterFactory
{
    public bool IsReusable => false;

    public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        return new UsuarioActivoFilter(context);
    }
}