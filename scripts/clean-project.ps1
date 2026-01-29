# Script de limpieza del proyecto
# Elimina archivos temporales, builds y logs

Write-Host "🧹 Iniciando limpieza del proyecto..." -ForegroundColor Green

# Limpiar builds de .NET
Write-Host "📁 Limpiando builds de .NET..." -ForegroundColor Yellow
dotnet clean --verbosity quiet

# Eliminar carpetas de build y temporales
$foldersToRemove = @(
    "bin",
    "obj", 
    "publish",
    "release",
    ".vs",
    "logs",
    "temp"
)

foreach ($folder in $foldersToRemove) {
    Get-ChildItem -Path . -Name $folder -Recurse -Directory | ForEach-Object {
        $fullPath = $_.FullName
        if (Test-Path $fullPath) {
            Write-Host "🗑️ Eliminando: $fullPath" -ForegroundColor Red
            Remove-Item $fullPath -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
}

# Eliminar archivos temporales específicos
$filesToRemove = @(
    "*.zip",
    "*.log",
    "*.tmp",
    "*.cache",
    "*.db",
    "*.db-shm",
    "*.db-wal"
)

foreach ($pattern in $filesToRemove) {
    Get-ChildItem -Path . -Name $pattern -Recurse -File | ForEach-Object {
        $fullPath = $_.FullName
        Write-Host "🗑️ Eliminando archivo: $fullPath" -ForegroundColor Red
        Remove-Item $fullPath -Force -ErrorAction SilentlyContinue
    }
}

# Restaurar paquetes NuGet
Write-Host "📦 Restaurando paquetes NuGet..." -ForegroundColor Yellow
dotnet restore --verbosity quiet

Write-Host "✅ Limpieza completada!" -ForegroundColor Green
Write-Host "💡 El proyecto está listo para desarrollo limpio" -ForegroundColor Cyan