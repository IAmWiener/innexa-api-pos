using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using innexa_api_sist_ventas.Data;
using innexa_api_sist_ventas.Models.Entities;
using innexa_api_sist_ventas.Attributes;
using System.Text.Json;

namespace innexa_api_sist_ventas.Controllers;

[ApiController]
[Route("api/productos")]
[Authorize] // Requiere autenticación
public class ProductosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerProductos(
        [FromQuery] string? buscar = null,
        [FromQuery] int? categoriaId = null,
        [FromQuery] bool? activo = true,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20)
    {
        var query = _context.Productos
            .Include(p => p.Categoria)
            .AsQueryable();

        if (!string.IsNullOrEmpty(buscar))
        {
            query = query.Where(p => p.Nombre.Contains(buscar) || p.Codigo.Contains(buscar));
        }

        if (categoriaId.HasValue)
        {
            query = query.Where(p => p.CategoriaId == categoriaId.Value);
        }

        if (activo.HasValue)
        {
            query = query.Where(p => p.Activo == activo.Value);
        }

        var productos = await query
            .OrderBy(p => p.Nombre)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        var productosDto = productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                descripcion = p.Descripcion,
                precio = p.Precio,
                inventario = p.Inventario,
                inventarioMinimo = p.InventarioMinimo,
                categoriaId = p.CategoriaId,
                categoria = new
                {
                    id = p.Categoria.Id,
                    nombre = p.Categoria.Nombre,
                    descripcion = p.Categoria.Descripcion
                },
                tallas = string.IsNullOrEmpty(p.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Tallas),
                colores = string.IsNullOrEmpty(p.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Colores),
                activo = p.Activo,
                fechaCreacion = p.FechaCreacion,
                fechaActualizacion = p.FechaActualizacion,
                stockBajo = p.Inventario <= p.InventarioMinimo
            })
            .ToList();

        return Ok(productosDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> ObtenerProducto(int id)
    {
        var producto = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.Id == id)
            .FirstOrDefaultAsync();

        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }

        var productoDto = new
        {
            id = producto.Id,
            codigo = producto.Codigo,
            nombre = producto.Nombre,
            descripcion = producto.Descripcion,
            precio = producto.Precio,
            inventario = producto.Inventario,
            inventarioMinimo = producto.InventarioMinimo,
            categoriaId = producto.CategoriaId,
            categoria = new
            {
                id = producto.Categoria.Id,
                nombre = producto.Categoria.Nombre,
                descripcion = producto.Categoria.Descripcion
            },
            tallas = string.IsNullOrEmpty(producto.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(producto.Tallas),
            colores = string.IsNullOrEmpty(producto.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(producto.Colores),
            activo = producto.Activo,
            fechaCreacion = producto.FechaCreacion,
            fechaActualizacion = producto.FechaActualizacion,
            stockBajo = producto.Inventario <= producto.InventarioMinimo
        };

        return Ok(productoDto);
    }

    [HttpPost]
    [EncargadoOSuperior] // Solo encargado o administrador pueden crear productos
    public async Task<ActionResult<object>> CrearProducto([FromBody] CrearProductoRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verificar si el código ya existe
        if (await _context.Productos.AnyAsync(p => p.Codigo == request.Codigo))
        {
            return BadRequest("Ya existe un producto con ese código");
        }

        var producto = new Product
        {
            Codigo = request.Codigo,
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Precio = request.Precio,
            Inventario = request.Inventario,
            InventarioMinimo = request.InventarioMinimo,
            CategoriaId = request.CategoriaId,
            Tallas = JsonSerializer.Serialize(request.Tallas ?? new string[0]),
            Colores = JsonSerializer.Serialize(request.Colores ?? new string[0]),
            Activo = true,
            FechaCreacion = DateTime.UtcNow,
            FechaActualizacion = DateTime.UtcNow
        };

        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerProducto), new { id = producto.Id }, new { id = producto.Id, message = "Producto creado exitosamente" });
    }

    [HttpPut("{id}")]
    [EncargadoOSuperior] // Solo encargado o administrador pueden actualizar productos
    public async Task<IActionResult> ActualizarProducto(int id, [FromBody] ActualizarProductoRequest request)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verificar si el código ya existe en otro producto
        if (await _context.Productos.AnyAsync(p => p.Codigo == request.Codigo && p.Id != id))
        {
            return BadRequest("Ya existe otro producto con ese código");
        }

        producto.Codigo = request.Codigo;
        producto.Nombre = request.Nombre;
        producto.Descripcion = request.Descripcion;
        producto.Precio = request.Precio;
        producto.Inventario = request.Inventario;
        producto.InventarioMinimo = request.InventarioMinimo;
        producto.CategoriaId = request.CategoriaId;
        producto.Tallas = JsonSerializer.Serialize(request.Tallas ?? new string[0]);
        producto.Colores = JsonSerializer.Serialize(request.Colores ?? new string[0]);
        producto.Activo = request.Activo;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Producto actualizado exitosamente" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound("Producto no encontrado");
        }

        // Soft delete - marcar como inactivo
        producto.Activo = false;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Producto desactivado exitosamente" });
    }

    [HttpGet("por-categoria/{categoriaId}")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerProductosPorCategoria(int categoriaId)
    {
        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => p.CategoriaId == categoriaId && p.Activo)
            .ToListAsync();

        var productosDto = productos.Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                descripcion = p.Descripcion,
                precio = p.Precio,
                inventario = p.Inventario,
                inventarioMinimo = p.InventarioMinimo,
                tallas = string.IsNullOrEmpty(p.Tallas) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Tallas),
                colores = string.IsNullOrEmpty(p.Colores) ? new string[0] : JsonSerializer.Deserialize<string[]>(p.Colores),
                stockBajo = p.Inventario <= p.InventarioMinimo
            })
            .ToList();

        return Ok(productosDto);
    }

    [HttpGet("buscar")]
    public async Task<ActionResult<IEnumerable<object>>> BuscarProductos([FromQuery] string termino)
    {
        if (string.IsNullOrEmpty(termino))
        {
            return BadRequest("El término de búsqueda es requerido");
        }

        var productos = await _context.Productos
            .Include(p => p.Categoria)
            .Where(p => (p.Nombre.Contains(termino) || p.Codigo.Contains(termino) || p.Descripcion!.Contains(termino)) && p.Activo)
            .Select(p => new
            {
                id = p.Id,
                codigo = p.Codigo,
                nombre = p.Nombre,
                descripcion = p.Descripcion,
                precio = p.Precio,
                inventario = p.Inventario,
                categoria = p.Categoria.Nombre,
                stockBajo = p.Inventario <= p.InventarioMinimo
            })
            .Take(20)
            .ToListAsync();

        return Ok(productos);
    }

    #region Categorías

    [HttpGet("~/api/categorias")]
    public async Task<ActionResult<IEnumerable<object>>> ObtenerCategorias()
    {
        var categorias = await _context.Categorias
            .Where(c => c.Activo)
            .Select(c => new
            {
                id = c.Id,
                nombre = c.Nombre,
                descripcion = c.Descripcion,
                activo = c.Activo,
                fechaCreacion = c.FechaCreacion,
                totalProductos = c.Productos.Count(p => p.Activo)
            })
            .OrderBy(c => c.nombre)
            .ToListAsync();

        return Ok(categorias);
    }

    [HttpPost("~/api/categorias")]
    public async Task<ActionResult<object>> CrearCategoria([FromBody] CrearCategoriaRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (await _context.Categorias.AnyAsync(c => c.Nombre == request.Nombre))
        {
            return BadRequest("Ya existe una categoría con ese nombre");
        }

        var categoria = new Category
        {
            Nombre = request.Nombre,
            Descripcion = request.Descripcion,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        return CreatedAtAction("ObtenerCategoria", "Categorias", new { id = categoria.Id }, new { id = categoria.Id, message = "Categoría creada exitosamente" });
    }

    [HttpPut("~/api/categorias/{id}")]
    public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] ActualizarCategoriaRequest request)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
        {
            return NotFound("Categoría no encontrada");
        }

        if (await _context.Categorias.AnyAsync(c => c.Nombre == request.Nombre && c.Id != id))
        {
            return BadRequest("Ya existe otra categoría con ese nombre");
        }

        categoria.Nombre = request.Nombre;
        categoria.Descripcion = request.Descripcion;
        categoria.Activo = request.Activo;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Categoría actualizada exitosamente" });
    }

    [HttpDelete("~/api/categorias/{id}")]
    public async Task<IActionResult> EliminarCategoria(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
        {
            return NotFound("Categoría no encontrada");
        }

        // Verificar si tiene productos asociados
        var tieneProductos = await _context.Productos.AnyAsync(p => p.CategoriaId == id && p.Activo);
        if (tieneProductos)
        {
            return BadRequest("No se puede eliminar la categoría porque tiene productos asociados");
        }

        categoria.Activo = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Categoría desactivada exitosamente" });
    }

    #endregion
}

// DTOs para las requests
public class CrearProductoRequest
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Inventario { get; set; }
    public int InventarioMinimo { get; set; }
    public int CategoriaId { get; set; }
    public string[]? Tallas { get; set; }
    public string[]? Colores { get; set; }
}

public class ActualizarProductoRequest
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public int Inventario { get; set; }
    public int InventarioMinimo { get; set; }
    public int CategoriaId { get; set; }
    public string[]? Tallas { get; set; }
    public string[]? Colores { get; set; }
    public bool Activo { get; set; }
}

public class CrearCategoriaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public class ActualizarCategoriaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }
}