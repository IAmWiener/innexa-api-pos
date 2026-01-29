# Script de despliegue a Azure App Service
# Ejecutar este script después de configurar las variables

# Variables (Personalizar según tus necesidades)
$resourceGroup = "innexa-pos-rg"
$appName = "innexa-pos-api"
$location = "West US 2"
$sku = "F1"  # Plan gratuito

Write-Host "🚀 Iniciando despliegue a Azure..." -ForegroundColor Green

# 1. Login a Azure (abrirá el navegador)
Write-Host "📋 Iniciando sesión en Azure..." -ForegroundColor Yellow
az login

# 2. Crear Resource Group
Write-Host "📁 Creando Resource Group..." -ForegroundColor Yellow
az group create --name $resourceGroup --location $location

# 3. Crear App Service Plan
Write-Host "⚙️ Creando App Service Plan..." -ForegroundColor Yellow
az appservice plan create --name "$appName-plan" --resource-group $resourceGroup --sku $sku --is-linux

# 4. Crear Web App
Write-Host "🌐 Creando Web App..." -ForegroundColor Yellow
az webapp create --name $appName --resource-group $resourceGroup --plan "$appName-plan" --runtime "DOTNETCORE|8.0"

# 5. Configurar variables de entorno
Write-Host "🔧 Configurando variables de entorno..." -ForegroundColor Yellow
# Nota: Estas se configurarán manualmente en el portal o aquí

# 6. Build y Deploy
Write-Host "🔨 Compilando aplicación..." -ForegroundColor Yellow
dotnet publish -c Release -o ./bin/Release/publish

# 7. Deploy usando ZIP
Write-Host "📦 Desplegando aplicación..." -ForegroundColor Yellow
Compress-Archive -Path "./bin/Release/publish/*" -DestinationPath "./deploy.zip" -Force
az webapp deploy --resource-group $resourceGroup --name $appName --src-path "./deploy.zip" --type zip

Write-Host "✅ Despliegue completado!" -ForegroundColor Green
Write-Host "🌍 URL: https://$appName.azurewebsites.net" -ForegroundColor Cyan

# Limpiar archivos temporales
Remove-Item "./deploy.zip" -Force
Remove-Item "./bin/Release/publish" -Recurse -Force

Write-Host "🔗 No olvides configurar:" -ForegroundColor Yellow
Write-Host "  - Cadena de conexión MySQL en Azure Portal" -ForegroundColor White
Write-Host "  - JWT SecretKey en Configuration" -ForegroundColor White
Write-Host "  - CORS settings si es necesario" -ForegroundColor White