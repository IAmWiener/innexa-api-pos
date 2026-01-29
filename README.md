# Sistema de Punto de Venta Innexa

Sistema completo de punto de venta con API REST desarrollado en .NET 8 y Entity Framework Core.

## 🏗️ Estructura del Proyecto

```
innexa-api-sist-ventas/
├── docs/                          # 📋 Documentación
│   ├── API_DOCUMENTATION_COMPLETE.md
│   ├── AUTH_README.md
│   └── API_DOCUMENTATION.md
├── scripts/                       # 🔧 Scripts de automatización
│   ├── deploy-azure.ps1
│   ├── Demo_POS_API.ps1
│   └── Demo_Simple.ps1
├── innexa-api-sist-ventas/        # 🎯 Proyecto principal
│   ├── Controllers/               # 🎮 Controladores API
│   ├── Models/                    # 📊 Modelos y DTOs
│   ├── Data/                      # 🗃️ Contexto de base de datos
│   ├── Services/                  # 🔧 Servicios de negocio
│   ├── Attributes/                # 🏷️ Atributos personalizados
│   ├── Extensions/                # 🔌 Extensiones
│   ├── Filters/                   # 🔍 Filtros
│   └── Properties/                # ⚙️ Configuraciones
├── .gitignore                     # 🚫 Archivos ignorados
├── innexa-api-sist-ventas.sln     # 🎯 Solución Visual Studio
└── README.md                      # 📖 Este archivo
```

## 🚀 Inicio Rápido

### 1. Requisitos Previos
- .NET 8 SDK
- MySQL 8.0+ o SQLite (para desarrollo)
- Visual Studio 2022 / VS Code

### 2. Configuración
```bash
# Clonar repositorio
git clone <repository-url>

# Restaurar paquetes
dotnet restore

# Configurar cadena de conexión en appsettings.json
# Ejecutar migraciones
dotnet ef database update

# Ejecutar proyecto
dotnet run
```

### 3. Acceso
- **API**: `https://localhost:7077`
- **Swagger**: `https://localhost:7077/swagger`

## 📋 Funcionalidades

### 🔐 Autenticación
- Login con JWT
- Roles: Administrador, Encargado, Cajero
- Gestión de usuarios

### 📦 Productos
- CRUD completo
- Categorías
- Control de inventario
- Tallas y colores
- Códigos únicos

### 🛍️ Punto de Venta
- Crear ventas
- Múltiples métodos de pago
- Cálculo automático de impuestos
- Control de stock en tiempo real

### 💰 Caja
- Apertura y cierre
- Movimientos automáticos
- Control de efectivo
- Reportes de caja

### 👥 Clientes
- Registro de clientes
- Historial de compras
- Estadísticas

### 📊 Reportes
- Ventas por período
- Productos más vendidos
- Inventario
- Dashboard ejecutivo

## 🗃️ Base de Datos

### Entidades Principales
- `Usuario` - Gestión de usuarios del sistema
- `Product` - Catálogo de productos
- `Category` - Categorías de productos
- `Customer` - Clientes
- `Sale` - Ventas
- `SaleItem` - Detalles de venta
- `CashRegister` - Registros de caja
- `CashMovement` - Movimientos de caja
- `DatosTienda` - Configuración de la tienda

## 🔧 Configuración

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=db_innexa_pos;Uid=root;Pwd=password;Port=3306;"
  },
  "Jwt": {
    "SecretKey": "your-secret-key",
    "Issuer": "innexa-pos-api",
    "Audience": "innexa-pos-frontend",
    "ExpirationInHours": 8
  }
}
```

## 🚀 Despliegue

### Azure App Service
```bash
# Usar script automatizado
.\scripts\deploy-azure.ps1

# O desde VS Code
# Ctrl+Shift+P → "Azure App Service: Deploy to Web App"
```

### Variables de Entorno (Producción)
- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection`
- `Jwt__SecretKey`

## 📖 Documentación

- **API Completa**: [docs/API_DOCUMENTATION_COMPLETE.md](docs/API_DOCUMENTATION_COMPLETE.md)
- **Autenticación**: [docs/AUTH_README.md](docs/AUTH_README.md)
- **Swagger**: `/swagger` (cuando la API está ejecutándose)

## 🧪 Testing

### Scripts de Demo
- `scripts/Demo_POS_API.ps1` - Demo completo de API
- `scripts/Demo_Simple.ps1` - Demo básico

### Datos de Prueba
Usuario por defecto:
- **Usuario**: `admin`
- **Contraseña**: `123456`
- **Rol**: Administrador

## 🔒 Seguridad

- Autenticación JWT
- Autorización basada en roles
- Validación de modelos
- CORS configurado
- Contraseñas hasheadas
- Filtros de seguridad

## 🛠️ Tecnologías

- **.NET 8** - Framework principal
- **Entity Framework Core 8** - ORM
- **MySQL** / **SQLite** - Base de datos
- **JWT** - Autenticación
- **Swagger** - Documentación API
- **AutoMapper** - Mapeo de objetos

## 📞 Soporte

Para soporte técnico o consultas, contactar al equipo de desarrollo.

---

*Desarrollado con ❤️ por el equipo Innexa*