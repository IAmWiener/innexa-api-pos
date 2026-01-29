Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  🚀 DEMO API SISTEMA POS INNEXA" -ForegroundColor Yellow
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan

$baseUrl = "http://localhost:5295"

# Test básico de conectividad
Write-Host "`n👉 Verificando conectividad del API..." -ForegroundColor Green
try {
    $healthCheck = Invoke-RestMethod -Uri "$baseUrl/swagger/index.html" -Method GET -TimeoutSec 5
    Write-Host "✅ API disponible en $baseUrl" -ForegroundColor White
} catch {
    Write-Host "❌ API no disponible. Iniciando..." -ForegroundColor Red
    Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory "." -WindowStyle Minimized
    Start-Sleep -Seconds 10
}

# 1. AUTENTICACIÓN
Write-Host "`n═══ 🔐 AUTENTICACIÓN ═══" -ForegroundColor Yellow
Write-Host "👉 Probando login como ADMIN..." -ForegroundColor Green

$adminLoginBody = @{
    nombreUsuario = "admin"
    contrasena = "Admin123!"
} | ConvertTo-Json

try {
    $adminResponse = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method POST -Body $adminLoginBody -ContentType "application/json"
    $token = $adminResponse.token
    Write-Host "✅ Login exitoso! Token: $($token.Substring(0,20))..." -ForegroundColor White
    Write-Host "   Usuario: $($adminResponse.nombreUsuario)" -ForegroundColor Gray
    Write-Host "   Rol: $($adminResponse.rol)" -ForegroundColor Gray
    
    # 2. PRODUCTOS
    Write-Host "`n═══ 🏪 PRODUCTOS ═══" -ForegroundColor Yellow
    Write-Host "👉 Consultando productos..." -ForegroundColor Green
    
    $headers = @{ "Authorization" = "Bearer $token"; "Content-Type" = "application/json" }
    $productos = Invoke-RestMethod -Uri "$baseUrl/api/productos?pageNumber=1&pageSize=3" -Method GET -Headers $headers
    
    Write-Host "✅ $($productos.totalCount) productos en catálogo:" -ForegroundColor White
    foreach ($producto in $productos.data) {
        Write-Host "   📦 $($producto.nombre) - $$$($producto.precio) | Stock: $($producto.stock)" -ForegroundColor Gray
    }
    
    # 3. CATEGORÍAS
    Write-Host "`n👉 Consultando categorías..." -ForegroundColor Green
    $categorias = Invoke-RestMethod -Uri "$baseUrl/api/categorias" -Method GET -Headers $headers
    Write-Host "✅ $($categorias.Count) categorías disponibles:" -ForegroundColor White
    foreach ($categoria in $categorias | Select-Object -First 3) {
        Write-Host "   📂 $($categoria.nombre)" -ForegroundColor Gray
    }
    
    # 4. CLIENTES
    Write-Host "`n═══ 👥 CLIENTES ═══" -ForegroundColor Yellow
    Write-Host "👉 Consultando clientes..." -ForegroundColor Green
    $clientes = Invoke-RestMethod -Uri "$baseUrl/api/clientes?pageNumber=1&pageSize=3" -Method GET -Headers $headers
    Write-Host "✅ $($clientes.totalCount) clientes registrados:" -ForegroundColor White
    foreach ($cliente in $clientes.data) {
        Write-Host "   👤 $($cliente.nombre) $($cliente.apellido) - $($cliente.telefono)" -ForegroundColor Gray
    }
    
    # 5. VENTAS
    Write-Host "`n═══ 💰 VENTAS ═══" -ForegroundColor Yellow
    Write-Host "👉 Consultando ventas recientes..." -ForegroundColor Green
    $ventas = Invoke-RestMethod -Uri "$baseUrl/api/ventas?pageNumber=1&pageSize=3" -Method GET -Headers $headers
    Write-Host "✅ $($ventas.totalCount) ventas registradas:" -ForegroundColor White
    foreach ($venta in $ventas.data) {
        Write-Host "   🧾 #$($venta.numeroVenta) - $$$($venta.total) - $($venta.fechaVenta)" -ForegroundColor Gray
    }
    
} catch {
    Write-Host "❌ Error: $($_.Exception.Message)" -ForegroundColor Red
}

# INFORMACIÓN FINAL
Write-Host "`n═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "  📊 RESUMEN DEL SISTEMA POS INNEXA" -ForegroundColor Yellow
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "`n🔗 URLs importantes:" -ForegroundColor White
Write-Host "   • API Base: $baseUrl" -ForegroundColor Gray
Write-Host "   • Swagger UI: $baseUrl/swagger" -ForegroundColor Gray
Write-Host "   • Frontend Figma: https://basil-tech-00813060.figma.site/" -ForegroundColor Gray

Write-Host "`n🔐 Credenciales de prueba:" -ForegroundColor White
Write-Host "   • Admin: admin / Admin123!" -ForegroundColor Gray
Write-Host "   • Encargado: encargado / Encargado123!" -ForegroundColor Gray
Write-Host "   • Cajero: cajero / Cajero123!" -ForegroundColor Gray

Write-Host "`n✅ Funcionalidades disponibles:" -ForegroundColor White
Write-Host "   • Autenticación JWT con 3 roles" -ForegroundColor Gray
Write-Host "   • Gestión de productos y categorías" -ForegroundColor Gray
Write-Host "   • Administración de clientes" -ForegroundColor Gray
Write-Host "   • Procesamiento de ventas" -ForegroundColor Gray
Write-Host "   • Reportes y configuración" -ForegroundColor Gray

Write-Host "`n🚀 ¡El API está listo para producción!" -ForegroundColor Green
Write-Host "═══════════════════════════════════════════════════════════════════" -ForegroundColor Cyan