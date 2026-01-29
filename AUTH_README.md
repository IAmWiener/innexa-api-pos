# Sistema de Autenticación JWT - API Sistema de Ventas

## Descripción

Este sistema implementa autenticación JWT (JSON Web Tokens) con control de acceso basado en roles para un sistema de punto de venta. Los usuarios pueden tener diferentes roles con permisos específicos.

## Roles de Usuario

### 1. Administrador (RolUsuario = 1)
- **Permisos completos**: Acceso a todas las funcionalidades
- **Gestión de usuarios**: Crear, editar y desactivar usuarios
- **Reportes completos**: Acceso a todos los reportes y métricas
- **Configuración**: Modificar configuración del sistema
- **Inventario**: Gestión completa de productos e inventario
- **Caja**: Apertura y cierre de cajas, gestión de turnos

### 2. Supervisor (RolUsuario = 2)
- **Gestión de productos**: Crear y editar productos
- **Reportes**: Acceso a reportes de ventas y productos
- **Caja**: Apertura y cierre de cajas
- **Inventario**: Gestión de inventario
- **Ventas**: Realizar y gestionar ventas

### 3. Cajero (RolUsuario = 3)
- **Ventas**: Realizar ventas
- **Consulta**: Ver productos y clientes
- **Inventario**: Solo consulta de stock
- **Caja**: Solo consulta del estado de caja

## Endpoints de Autenticación

### Login
```
POST /api/auth/login
Content-Type: application/json

{
  "nombreUsuario": "admin",
  "contrasena": "Admin123!"
}

Respuesta exitosa:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracion": "2024-01-15T10:30:00",
  "usuario": {
    "id": 1,
    "nombreUsuario": "admin",
    "nombreCompleto": "Administrador",
    "email": "admin@ejemplo.com",
    "rol": "Administrador",
    "estado": true
  },
  "menus": [
    {
      "nombre": "Dashboard",
      "ruta": "/dashboard",
      "icono": "dashboard"
    },
    {
      "nombre": "Productos",
      "ruta": "/productos",
      "icono": "inventory",
      "submenus": [
        {
          "nombre": "Lista de Productos",
          "ruta": "/productos",
          "permiso": "productos.ver"
        },
        {
          "nombre": "Crear Producto",
          "ruta": "/productos/crear",
          "permiso": "productos.crear"
        }
      ]
    }
  ]
}
```

### Perfil de Usuario
```
GET /api/auth/perfil
Authorization: Bearer {token}

Respuesta:
{
  "id": 1,
  "nombreUsuario": "admin",
  "nombreCompleto": "Administrador",
  "email": "admin@ejemplo.com",
  "rol": "Administrador",
  "estado": true
}
```

### Cambiar Contraseña
```
PUT /api/auth/cambiar-contrasena
Authorization: Bearer {token}
Content-Type: application/json

{
  "contrasenaActual": "Admin123!",
  "nuevaContrasena": "NuevaContrasena123!",
  "confirmarContrasena": "NuevaContrasena123!"
}
```

### Crear Usuario (Solo Administradores)
```
POST /api/auth/usuarios
Authorization: Bearer {token}
Content-Type: application/json

{
  "nombreUsuario": "cajero1",
  "nombreCompleto": "Juan Pérez",
  "email": "juan@ejemplo.com",
  "contrasena": "Temp123!",
  "rol": 3
}
```

## Uso en el Frontend

### 1. Almacenar Token
Después del login exitoso, almacenar el token en localStorage o sessionStorage:

```javascript
// Almacenar token después del login
localStorage.setItem('auth_token', response.data.token);
localStorage.setItem('user_info', JSON.stringify(response.data.usuario));
localStorage.setItem('user_menus', JSON.stringify(response.data.menus));
```

### 2. Configurar Headers para Requests
Incluir el token en todas las requests subsecuentes:

```javascript
// Axios interceptor
axios.interceptors.request.use(function (config) {
    const token = localStorage.getItem('auth_token');
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

// O manualmente en cada request
const response = await fetch('/api/productos', {
    headers: {
        'Authorization': `Bearer ${token}`,
        'Content-Type': 'application/json'
    }
});
```

### 3. Generar Menús Dinámicos
Usar la respuesta del login para generar menús basados en permisos:

```javascript
function generarMenus(menus) {
    return menus.map(menu => ({
        nombre: menu.nombre,
        ruta: menu.ruta,
        icono: menu.icono,
        submenus: menu.submenus?.filter(submenu => 
            tienePermiso(submenu.permiso)
        ) || []
    }));
}

function tienePermiso(permiso) {
    const userInfo = JSON.parse(localStorage.getItem('user_info'));
    // Lógica para verificar permisos basada en el rol
    return true; // Implementar lógica específica
}
```

### 4. Manejo de Errores de Autenticación
Implementar interceptor para manejar errores 401/403:

```javascript
axios.interceptors.response.use(
    response => response,
    error => {
        if (error.response?.status === 401) {
            // Token expirado o inválido
            localStorage.removeItem('auth_token');
            localStorage.removeItem('user_info');
            localStorage.removeItem('user_menus');
            window.location.href = '/login';
        } else if (error.response?.status === 403) {
            // Sin permisos suficientes
            alert('No tienes permisos para realizar esta acción');
        }
        return Promise.reject(error);
    }
);
```

## Configuración de Desarrollo

### Variables de Entorno
Asegurar que el archivo `appsettings.json` contenga:

```json
{
  "Jwt": {
    "Key": "mi-clave-super-secreta-de-al-menos-32-caracteres",
    "Issuer": "innexa-api-sist-ventas",
    "Audience": "innexa-api-sist-ventas-client",
    "ExpireMinutes": 480
  }
}
```

### Usuario por Defecto
El sistema incluye un usuario administrador por defecto:

- **Usuario**: `admin`
- **Contraseña**: `Admin123!`
- **Rol**: Administrador

## Seguridad

### Configuración de Contraseñas
- Mínimo 8 caracteres
- Al menos una letra mayúscula
- Al menos una letra minúscula
- Al menos un número
- Al menos un carácter especial (!@#$%^&*)

### Hashing de Contraseñas
- Algoritmo: PBKDF2 con SHA256
- Iteraciones: 10,000
- Salt: Generado aleatoriamente de 128 bits

### Expiración de Tokens
- Tiempo de vida: 8 horas (480 minutos)
- Sin refresh tokens (implementar si es necesario)

## Estructura de Permisos

```
Administrador:
- usuarios.crear
- usuarios.editar
- usuarios.eliminar
- productos.crear
- productos.editar
- productos.eliminar
- reportes.ventas
- reportes.productos
- reportes.inventario
- caja.abrir
- caja.cerrar
- configuracion.editar

Supervisor:
- productos.crear
- productos.editar
- productos.ver
- reportes.ventas
- reportes.productos
- caja.abrir
- caja.cerrar
- ventas.crear

Cajero:
- productos.ver
- ventas.crear
- clientes.ver
- caja.ver
```

## Testing

Para probar el sistema de autenticación:

1. **Login como administrador**:
   ```bash
   curl -X POST "https://localhost:7154/api/auth/login" \
        -H "Content-Type: application/json" \
        -d '{"nombreUsuario":"admin","contrasena":"Admin123!"}'
   ```

2. **Acceder a endpoint protegido**:
   ```bash
   curl -X GET "https://localhost:7154/api/productos" \
        -H "Authorization: Bearer {token_recibido}"
   ```

3. **Probar diferentes roles**:
   - Crear usuarios con diferentes roles usando el endpoint de creación
   - Hacer login con cada usuario
   - Intentar acceder a endpoints restringidos

## Solución de Problemas

### Token Inválido
- Verificar que el header Authorization esté bien formado: `Bearer {token}`
- Comprobar que el token no haya expirado
- Validar que la clave JWT en appsettings.json sea correcta

### 403 Forbidden
- Verificar que el usuario tenga el rol adecuado
- Comprobar que el usuario esté activo (`estado = true`)
- Revisar los permisos requeridos para el endpoint

### Usuario Inactivo
- Verificar en la base de datos que el campo `Estado` del usuario sea `true`
- Solo administradores pueden reactivar usuarios

## Próximas Mejoras

1. **Refresh Tokens**: Implementar tokens de renovación
2. **Auditoría**: Registro de accesos y cambios
3. **Bloqueo de Cuenta**: Bloquear después de múltiples intentos fallidos
4. **2FA**: Autenticación de dos factores
5. **RBAC Avanzado**: Sistema más granular de permisos
6. **Session Management**: Gestión de sesiones activas