# Script de build y deploy limpio
# Compila la aplicacion y prepara para despliegue

Write-Host "Iniciando build limpio..." -ForegroundColor Green

# Limpiar proyecto
Write-Host "Limpiando proyecto..." -ForegroundColor Yellow
dotnet clean

# Restaurar paquetes
Write-Host "Restaurando paquetes..." -ForegroundColor Yellow
dotnet restore

# Build en Release
Write-Host "Compilando en modo Release..." -ForegroundColor Yellow
dotnet build -c Release

# Verificar que el build fue exitoso
if ($LASTEXITCODE -eq 0) {
    Write-Host "Build exitoso!" -ForegroundColor Green
    
    # Crear publish para Azure
    Write-Host "Creando build para deploy..." -ForegroundColor Yellow
    dotnet publish -c Release -o ./temp-deploy
    
    if (Test-Path "./temp-deploy") {
        # Crear ZIP para Azure
        Write-Host "Creando ZIP para Azure..." -ForegroundColor Yellow
        Compress-Archive -Path "./temp-deploy/*" -DestinationPath "./innexa-api-azure.zip" -Force
        
        # Limpiar carpeta temporal
        Remove-Item "./temp-deploy" -Recurse -Force -ErrorAction SilentlyContinue
        
        Write-Host "Deploy package creado: innexa-api-azure.zip" -ForegroundColor Cyan
        Write-Host "Listo para subir a Azure App Service!" -ForegroundColor Green
    }
} else {
    Write-Host "Error en el build. Revisar errores." -ForegroundColor Red
}