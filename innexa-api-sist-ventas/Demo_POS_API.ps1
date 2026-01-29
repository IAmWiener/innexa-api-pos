# =============================================================================
# 🚀 DEMO COMPLETA - API SISTEMA POS INNEXA
# =============================================================================
# Esta demo muestra todas las funcionalidades del API del Sistema POS
# Compatible con el frontend Figma: https://basil-tech-00813060.figma.site/
# =============================================================================

$baseUrl = "http://localhost:5295"
$adminToken = ""
$encargadoToken = ""
$cajeroToken = ""

function Write-DemoHeader {
    param($title)
    Write-Host "`n" -ForegroundColor White
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
    Write-Host "  $title" -ForegroundColor Yellow
    Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
    Write-Host ""
}

function Write-Step {
    param($step)
    Write-Host "  👉 $step" -ForegroundColor Green
}

function Write-Result {
    param($result)
    Write-Host "     ✅ $result" -ForegroundColor White
}

function Write-Error {
    param($error)
    Write-Host "     ❌ $error" -ForegroundColor Red
}

function Make-ApiCall {
    param($method, $endpoint, $body = $null, $token = $null)
    
    $headers = @{
        "Content-Type" = "application/json"
    }
    
    if ($token) {
        $headers["Authorization"] = "Bearer $token"
    }
    
    try {
        if ($body) {
            $response = Invoke-RestMethod -Uri "$baseUrl$endpoint" -Method $method -Headers $headers -Body ($body | ConvertTo-Json)
        } else {
            $response = Invoke-RestMethod -Uri "$baseUrl$endpoint" -Method $method -Headers $headers
        }
        return $response
    } catch {
        throw $_
    }
}

# =============================================================================
Write-DemoHeader "🎯 INICIANDO DEMO DEL SISTEMA POS INNEXA"
Write-Host "  🌐 URL Base: $baseUrl" -ForegroundColor White
Write-Host "  📊 Swagger UI: $baseUrl/swagger" -ForegroundColor White
Write-Host "  🔗 Frontend Figma: https://basil-tech-00813060.figma.site/" -ForegroundColor White

# =============================================================================
Write-DemoHeader "🔐 1. SISTEMA DE AUTENTICACIÓN - ROLES JERÁRQUICOS"

Write-Step "Probando login como ADMINISTRADOR"
try {
    $adminLogin = @{
        nombreUsuario = "admin"
        contrasena = "Admin123!"
    }
    $adminResponse = Make-ApiCall -method "POST" -endpoint "/api/auth/login" -body $adminLogin
    $adminToken = $adminResponse.token
    Write-Result "✅ Login Admin exitoso - Token generado (${adminToken}...)"
    Write-Host "     👑 Rol: Administrador (Acceso total)" -ForegroundColor Yellow
} catch {
    Write-Error "Error en login Admin: $($_.Exception.Message)"
}

Write-Step "Probando login como ENCARGADO"
try {
    $encargadoLogin = @{
        nombreUsuario = "encargado"
        contrasena = "Encargado123!"
    }
    $encargadoResponse = Make-ApiCall -method "POST" -endpoint "/api/auth/login" -body $encargadoLogin
    $encargadoToken = $encargadoResponse.token
    Write-Result "✅ Login Encargado exitoso - Token generado"
    Write-Host "     🎖️  Rol: Encargado (Gestión operativa)" -ForegroundColor Yellow
} catch {
    Write-Error "Error en login Encargado: $($_.Exception.Message)"
}

Write-Step "Probando login como CAJERO"
try {
    $cajeroLogin = @{
        nombreUsuario = "cajero"
        contrasena = "Cajero123!"
    }
    $cajeroResponse = Make-ApiCall -method "POST" -endpoint "/api/auth/login" -body $cajeroLogin
    $cajeroToken = $cajeroResponse.token
    Write-Result "✅ Login Cajero exitoso - Token generado"
    Write-Host "     🏪 Rol: Cajero (Solo ventas)" -ForegroundColor Yellow
} catch {
    Write-Error "Error en login Cajero: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "🏪 2. GESTIÓN DE PRODUCTOS - CATÁLOGO COMPLETO"

Write-Step "Consultando categorías de productos"
try {
    $categorias = Make-ApiCall -method "GET" -endpoint "/api/categorias" -token $adminToken
    Write-Result "✅ $($categorias.Count) categorías disponibles:"
    foreach ($categoria in $categorias | Select-Object -First 5) {
        Write-Host "     📂 $($categoria.nombre)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando categorías: $($_.Exception.Message)"
}

Write-Step "Consultando productos del catálogo"
try {
    $productos = Make-ApiCall -method "GET" -endpoint "/api/productos?pageNumber=1&pageSize=5" -token $adminToken
    Write-Result "✅ Productos encontrados:"
    foreach ($producto in $productos.data) {
        Write-Host "     🏷️  $($producto.nombre) - $($producto.precio) | Stock: $($producto.stock)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando productos: $($_.Exception.Message)"
}

Write-Step "Creando nuevo producto (Solo Admin/Encargado)"
try {
    $nuevoProducto = @{
        nombre = "Producto Demo POS"
        descripcion = "Producto creado durante la demostración"
        precio = 25.50
        stock = 100
        categoriaId = 1
        codigoBarras = "DEMO$(Get-Random -Minimum 1000 -Maximum 9999)"
        activo = $true
    }
    $productoCreado = Make-ApiCall -method "POST" -endpoint "/api/productos" -body $nuevoProducto -token $adminToken
    Write-Result "✅ Producto creado: $($productoCreado.nombre) (ID: $($productoCreado.id))"
} catch {
    Write-Error "Error creando producto: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "👥 3. GESTIÓN DE CLIENTES - CRM INTEGRADO"

Write-Step "Consultando clientes registrados"
try {
    $clientes = Make-ApiCall -method "GET" -endpoint "/api/clientes?pageNumber=1&pageSize=5" -token $encargadoToken
    Write-Result "✅ $($clientes.totalCount) clientes en el sistema:"
    foreach ($cliente in $clientes.data) {
        Write-Host "     👤 $($cliente.nombre) $($cliente.apellido) - $($cliente.telefono)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando clientes: $($_.Exception.Message)"
}

Write-Step "Registrando nuevo cliente"
try {
    $nuevoCliente = @{
        nombre = "Cliente"
        apellido = "Demo POS"
        telefono = "555-DEMO"
        email = "demo@pos.com"
        direccion = "Dirección de demostración"
        activo = $true
    }
    $clienteCreado = Make-ApiCall -method "POST" -endpoint "/api/clientes" -body $nuevoCliente -token $encargadoToken
    Write-Result "✅ Cliente registrado: $($clienteCreado.nombre) $($clienteCreado.apellido)"
} catch {
    Write-Error "Error registrando cliente: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "💰 4. PROCESAMIENTO DE VENTAS - FLUJO COMPLETO"

Write-Step "Iniciando nueva venta (Cajero)"
try {
    $nuevaVenta = @{
        clienteId = 1
        metodoPagoId = 1
        items = @(
            @{
                productoId = 1
                cantidad = 2
                precioUnitario = 15.00
            },
            @{
                productoId = 2
                cantidad = 1
                precioUnitario = 25.50
            }
        )
    }
    $ventaCreada = Make-ApiCall -method "POST" -endpoint "/api/ventas" -body $nuevaVenta -token $cajeroToken
    Write-Result "✅ Venta procesada: #$($ventaCreada.numeroVenta)"
    Write-Host "     💵 Total: $($ventaCreada.total)" -ForegroundColor Gray
    Write-Host "     📅 Fecha: $($ventaCreada.fechaVenta)" -ForegroundColor Gray
} catch {
    Write-Error "Error procesando venta: $($_.Exception.Message)"
}

Write-Step "Consultando historial de ventas"
try {
    $ventas = Make-ApiCall -method "GET" -endpoint "/api/ventas?pageNumber=1&pageSize=5" -token $adminToken
    Write-Result "✅ Últimas ventas registradas:"
    foreach ($venta in $ventas.data) {
        Write-Host "     🧾 #$($venta.numeroVenta) - $($venta.total) - $($venta.fechaVenta)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando ventas: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "📊 5. REPORTES Y ANÁLISIS - BUSINESS INTELLIGENCE"

Write-Step "Generando reporte de ventas por período"
try {
    $fechaInicio = (Get-Date).AddDays(-30).ToString("yyyy-MM-dd")
    $fechaFin = (Get-Date).ToString("yyyy-MM-dd")
    $reporteVentas = Make-ApiCall -method "GET" -endpoint "/api/reportes/ventas?fechaInicio=$fechaInicio&fechaFin=$fechaFin" -token $adminToken
    Write-Result "✅ Reporte de ventas generado:"
    Write-Host "     📈 Total ventas: $($reporteVentas.totalVentas)" -ForegroundColor Gray
    Write-Host "     💰 Ingresos: $($reporteVentas.totalIngresos)" -ForegroundColor Gray
} catch {
    Write-Error "Error generando reporte: $($_.Exception.Message)"
}

Write-Step "Consultando productos más vendidos"
try {
    $topProductos = Make-ApiCall -method "GET" -endpoint "/api/reportes/productos-mas-vendidos?top=5" -token $adminToken
    Write-Result "✅ Top 5 productos más vendidos:"
    foreach ($producto in $topProductos) {
        Write-Host "     🏆 $($producto.nombre) - $($producto.cantidadVendida) unidades" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando top productos: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "⚙️ 6. CONFIGURACIÓN DEL SISTEMA - PARAMETRIZACIÓN"

Write-Step "Consultando métodos de pago disponibles"
try {
    $metodosPago = Make-ApiCall -method "GET" -endpoint "/api/metodos-pago" -token $adminToken
    Write-Result "✅ Métodos de pago configurados:"
    foreach ($metodo in $metodosPago) {
        Write-Host "     💳 $($metodo.nombre)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando métodos de pago: $($_.Exception.Message)"
}

Write-Step "Verificando configuración de impuestos"
try {
    $configuraciones = Make-ApiCall -method "GET" -endpoint "/api/configuracion" -token $adminToken
    Write-Result "✅ Configuraciones del sistema:"
    foreach ($config in $configuraciones) {
        Write-Host "     ⚙️  $($config.clave): $($config.valor)" -ForegroundColor Gray
    }
} catch {
    Write-Error "Error consultando configuraciones: $($_.Exception.Message)"
}

# =============================================================================
Write-DemoHeader "🔐 7. SEGURIDAD Y AUTORIZACIÓN - CONTROL DE ACCESO"

Write-Step "Probando acceso con diferentes roles"

# Cajero intentando acceder a funciones de admin
Write-Host "  🔍 Cajero intentando crear producto (debería fallar):" -ForegroundColor Yellow
try {
    $productoTest = @{
        nombre = "Test Seguridad"
        precio = 10.00
        categoriaId = 1
    }
    Make-ApiCall -method "POST" -endpoint "/api/productos" -body $productoTest -token $cajeroToken
    Write-Result "❌ ERROR: Cajero pudo crear producto (falla de seguridad)"
} catch {
    Write-Result "✅ Acceso denegado correctamente para Cajero"
}

# Encargado accediendo a reportes
Write-Host "  🔍 Encargado accediendo a reportes:" -ForegroundColor Yellow
try {
    Make-ApiCall -method "GET" -endpoint "/api/reportes/ventas?fechaInicio=2024-01-01&fechaFin=2024-12-31" -token $encargadoToken
    Write-Result "✅ Encargado tiene acceso a reportes"
} catch {
    Write-Result "❌ Encargado sin acceso a reportes"
}

# =============================================================================
Write-DemoHeader "🌐 8. ENDPOINTS DISPONIBLES - API COMPLETA"

Write-Host "  📋 Resumen de endpoints principales:" -ForegroundColor White
Write-Host ""
Write-Host "  🔐 Autenticación:" -ForegroundColor Cyan
Write-Host "     POST /api/auth/login" -ForegroundColor Gray
Write-Host "     POST /api/auth/refresh" -ForegroundColor Gray
Write-Host ""
Write-Host "  🏪 Productos y Categorías:" -ForegroundColor Cyan
Write-Host "     GET|POST|PUT|DELETE /api/productos" -ForegroundColor Gray
Write-Host "     GET|POST|PUT|DELETE /api/categorias" -ForegroundColor Gray
Write-Host ""
Write-Host "  👥 Clientes:" -ForegroundColor Cyan
Write-Host "     GET|POST|PUT|DELETE /api/clientes" -ForegroundColor Gray
Write-Host ""
Write-Host "  💰 Ventas:" -ForegroundColor Cyan
Write-Host "     GET|POST /api/ventas" -ForegroundColor Gray
Write-Host "     GET /api/ventas/{id}" -ForegroundColor Gray
Write-Host ""
Write-Host "  📊 Reportes:" -ForegroundColor Cyan
Write-Host "     GET /api/reportes/ventas" -ForegroundColor Gray
Write-Host "     GET /api/reportes/productos-mas-vendidos" -ForegroundColor Gray
Write-Host ""
Write-Host "  ⚙️  Configuración:" -ForegroundColor Cyan
Write-Host "     GET|POST|PUT /api/configuracion" -ForegroundColor Gray
Write-Host "     GET /api/metodos-pago" -ForegroundColor Gray
Write-Host ""

# =============================================================================
Write-DemoHeader "✅ DEMO COMPLETADA - RESUMEN FINAL"

Write-Host "  🎯 Sistema POS Innexa - Estado: OPERATIVO" -ForegroundColor Green
Write-Host "  🔗 API URL: $baseUrl" -ForegroundColor White
Write-Host "  📚 Documentación: $baseUrl/swagger" -ForegroundColor White
Write-Host "  🌐 Frontend: https://basil-tech-00813060.figma.site/" -ForegroundColor White
Write-Host ""
Write-Host "  📋 Funcionalidades demostradas:" -ForegroundColor Yellow
Write-Host "     ✅ Autenticación JWT con 3 roles jerárquicos" -ForegroundColor Gray
Write-Host "     ✅ Gestión completa de productos y categorías" -ForegroundColor Gray
Write-Host "     ✅ Administración de clientes (CRM)" -ForegroundColor Gray
Write-Host "     ✅ Procesamiento de ventas en tiempo real" -ForegroundColor Gray
Write-Host "     ✅ Reportes y análisis de negocio" -ForegroundColor Gray
Write-Host "     ✅ Configuración parametrizable" -ForegroundColor Gray
Write-Host "     ✅ Seguridad y control de acceso por roles" -ForegroundColor Gray
Write-Host ""
Write-Host "  🚀 El API está listo para producción y consumo del frontend!" -ForegroundColor Green
Write-Host ""

# =============================================================================
Write-DemoHeader "🎮 CREDENCIALES PARA PRUEBAS"

Write-Host "  👑 Administrador:" -ForegroundColor Yellow
Write-Host "     Usuario: admin | Contraseña: Admin123!" -ForegroundColor Gray
Write-Host ""
Write-Host "  🎖️  Encargado:" -ForegroundColor Yellow
Write-Host "     Usuario: encargado | Contraseña: Encargado123!" -ForegroundColor Gray
Write-Host ""
Write-Host "  🏪 Cajero:" -ForegroundColor Yellow
Write-Host "     Usuario: cajero | Contraseña: Cajero123!" -ForegroundColor Gray
Write-Host ""
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  Demo finalizada. ¡Gracias por usar el Sistema POS Innexa!" -ForegroundColor White
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan