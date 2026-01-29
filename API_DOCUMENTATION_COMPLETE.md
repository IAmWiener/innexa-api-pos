# Documentación API - Sistema de Ventas Innexa

## Información General
- **URL Base**: `https://localhost:7077/api` (ajustar según el entorno)
- **Autenticación**: Bearer Token JWT (excepto para el endpoint de login)
- **Formato de respuesta**: JSON
- **Codificación**: UTF-8

## Autenticación

### Headers Requeridos
```
Authorization: Bearer {token}
Content-Type: application/json
```

---

## 🔐 AUTH - Autenticación

### POST /api/auth/login
**Descripción**: Iniciar sesión en el sistema

**Request Body**:
```json
{
  "nombreUsuario": "admin",
  "contrasena": "123456"
}
```

**Response (200)**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracion": "2026-01-29T08:00:00Z",
  "usuario": {
    "id": 1,
    "nombreUsuario": "admin",
    "nombreCompleto": "Administrador Sistema",
    "correoElectronico": "admin@example.com",
    "rol": "Administrador",
    "activo": true,
    "fechaRegistro": "2024-01-01T00:00:00Z",
    "ultimoAcceso": "2026-01-28T12:30:00Z"
  },
  "permisos": ["ventas", "productos", "clientes", "reportes", "configuracion", "caja"]
}
```

**Errores**:
- `400`: Credenciales inválidas

### GET /api/auth/perfil
**Descripción**: Obtener información del usuario autenticado
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "id": 1,
  "nombreCompleto": "Administrador Sistema",
  "nombreUsuario": "admin",
  "correoElectronico": "admin@example.com",
  "rol": "Administrador",
  "activo": true,
  "fechaRegistro": "2024-01-01T00:00:00Z",
  "ultimoAcceso": "2026-01-28T12:30:00Z"
}
```

### POST /api/auth/cambiar-contrasena
**Descripción**: Cambiar contraseña del usuario autenticado
**Requiere**: Autenticación

**Request Body**:
```json
{
  "contrasenaActual": "contraseñaActual123",
  "nuevaContrasena": "nuevaContraseña456"
}
```

**Response (200)**:
```json
{
  "message": "Contraseña actualizada exitosamente"
}
```

---

## 📦 PRODUCTOS - Gestión de Productos

### GET /api/productos
**Descripción**: Listar productos con filtros y paginación
**Requiere**: Autenticación

**Query Parameters**:
- `buscar` (string, opcional): Búsqueda por nombre o código
- `categoriaId` (int, opcional): Filtrar por categoría
- `activo` (bool, opcional, default: true): Estado del producto
- `pagina` (int, opcional, default: 1): Número de página
- `tamanoPagina` (int, opcional, default: 20): Elementos por página

**Response (200)**:
```json
[
  {
    "id": 1,
    "codigo": "PROD001",
    "nombre": "Producto Ejemplo",
    "descripcion": "Descripción del producto",
    "precio": 29.99,
    "inventario": 150,
    "inventarioMinimo": 10,
    "categoriaId": 1,
    "categoria": {
      "id": 1,
      "nombre": "Categoría Ejemplo",
      "descripcion": "Descripción de la categoría"
    },
    "tallas": ["S", "M", "L", "XL"],
    "colores": ["Azul", "Rojo", "Verde"],
    "activo": true,
    "fechaCreacion": "2024-01-01T00:00:00Z",
    "fechaActualizacion": "2026-01-28T10:30:00Z",
    "stockBajo": false
  }
]
```

### GET /api/productos/{id}
**Descripción**: Obtener un producto específico por ID
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "id": 1,
  "codigo": "PROD001",
  "nombre": "Producto Ejemplo",
  "descripcion": "Descripción del producto",
  "precio": 29.99,
  "inventario": 150,
  "inventarioMinimo": 10,
  "categoriaId": 1,
  "categoria": {
    "id": 1,
    "nombre": "Categoría Ejemplo",
    "descripcion": "Descripción de la categoría"
  },
  "tallas": ["S", "M", "L", "XL"],
  "colores": ["Azul", "Rojo", "Verde"],
  "activo": true,
  "fechaCreacion": "2024-01-01T00:00:00Z",
  "fechaActualizacion": "2026-01-28T10:30:00Z",
  "stockBajo": false
}
```

### POST /api/productos
**Descripción**: Crear un nuevo producto
**Requiere**: Autenticación + Rol Encargado o superior

**Request Body**:
```json
{
  "codigo": "PROD002",
  "nombre": "Nuevo Producto",
  "descripcion": "Descripción del nuevo producto",
  "precio": 45.50,
  "inventario": 100,
  "inventarioMinimo": 15,
  "categoriaId": 1,
  "tallas": ["S", "M", "L"],
  "colores": ["Negro", "Blanco"]
}
```

**Response (201)**:
```json
{
  "id": 2,
  "message": "Producto creado exitosamente"
}
```

### PUT /api/productos/{id}
**Descripción**: Actualizar un producto existente
**Requiere**: Autenticación + Rol Encargado o superior

**Request Body**:
```json
{
  "codigo": "PROD001_UPD",
  "nombre": "Producto Actualizado",
  "descripcion": "Nueva descripción",
  "precio": 35.00,
  "inventario": 200,
  "inventarioMinimo": 20,
  "categoriaId": 1,
  "tallas": ["S", "M", "L", "XL"],
  "colores": ["Azul", "Rojo"],
  "activo": true
}
```

**Response (200)**:
```json
{
  "message": "Producto actualizado exitosamente"
}
```

### DELETE /api/productos/{id}
**Descripción**: Desactivar un producto (soft delete)
**Requiere**: Autenticación + Rol Encargado o superior

**Response (200)**:
```json
{
  "message": "Producto desactivado exitosamente"
}
```

### GET /api/productos/categorias
**Descripción**: Listar todas las categorías
**Requiere**: Autenticación

**Response (200)**:
```json
[
  {
    "id": 1,
    "nombre": "Categoría Ejemplo",
    "descripcion": "Descripción de la categoría",
    "activo": true,
    "totalProductos": 25,
    "fechaCreacion": "2024-01-01T00:00:00Z"
  }
]
```

### POST /api/productos/categorias
**Descripción**: Crear una nueva categoría
**Requiere**: Autenticación + Rol Encargado o superior

**Request Body**:
```json
{
  "nombre": "Nueva Categoría",
  "descripcion": "Descripción de la nueva categoría"
}
```

**Response (201)**:
```json
{
  "id": 2,
  "message": "Categoría creada exitosamente"
}
```

---

## 🛍️ PUNTO DE VENTA

### POST /api/punto-venta/nueva-venta
**Descripción**: Crear una nueva venta
**Requiere**: Autenticación

**Request Body**:
```json
{
  "clienteId": 1,
  "productos": [
    {
      "productoId": 1,
      "cantidad": 2,
      "precioUnitario": 29.99,
      "tallaSeleccionada": "M",
      "colorSeleccionado": "Azul"
    },
    {
      "productoId": 2,
      "cantidad": 1,
      "precioUnitario": null,
      "tallaSeleccionada": null,
      "colorSeleccionado": "Negro"
    }
  ],
  "porcentajeDescuento": 10.0,
  "metodoPago": "Efectivo",
  "montoRecibido": 100.00,
  "notas": "Venta con descuento especial"
}
```

**Response (200)**:
```json
{
  "message": "Venta creada exitosamente",
  "venta": {
    "id": 1,
    "numeroVenta": "001",
    "total": 85.49,
    "cambio": 14.51,
    "metodoPago": "Efectivo",
    "fecha": "2026-01-28T15:30:00Z",
    "productos": [
      {
        "productoId": 1,
        "cantidad": 2,
        "precioUnitario": 29.99,
        "precioTotal": 59.98
      }
    ]
  }
}
```

### GET /api/punto-venta/productos-disponibles
**Descripción**: Obtener productos disponibles para venta (con stock)
**Requiere**: Autenticación

**Query Parameters**:
- `buscar` (string, opcional): Búsqueda por nombre o código
- `categoriaId` (int, opcional): Filtrar por categoría

**Response (200)**:
```json
[
  {
    "id": 1,
    "codigo": "PROD001",
    "nombre": "Producto Ejemplo",
    "descripcion": "Descripción del producto",
    "precio": 29.99,
    "inventario": 150,
    "categoria": {
      "id": 1,
      "nombre": "Categoría Ejemplo"
    },
    "tallas": ["S", "M", "L", "XL"],
    "colores": ["Azul", "Rojo", "Verde"],
    "stockBajo": false
  }
]
```

### POST /api/punto-venta/procesar-pago
**Descripción**: Procesar el pago de una venta
**Requiere**: Autenticación

**Request Body**:
```json
{
  "ventaId": 1,
  "metodoPago": "Tarjeta",
  "montoRecibido": 85.49
}
```

**Response (200)**:
```json
{
  "message": "Pago procesado exitosamente",
  "venta": {
    "id": 1,
    "numeroVenta": "001",
    "total": 85.49,
    "montoRecibido": 85.49,
    "cambio": 0.00,
    "metodoPago": "Tarjeta"
  }
}
```

### GET /api/punto-venta/ultimas-ventas
**Descripción**: Obtener las últimas ventas realizadas
**Requiere**: Autenticación

**Query Parameters**:
- `limite` (int, opcional, default: 10): Número de ventas a retornar

**Response (200)**:
```json
[
  {
    "id": 1,
    "numeroVenta": "001",
    "fecha": "2026-01-28T15:30:00Z",
    "cliente": "Juan Pérez",
    "total": 85.49,
    "metodoPago": "Efectivo",
    "productos": [
      {
        "nombre": "Producto Ejemplo",
        "cantidad": 2,
        "precio": 29.99
      }
    ],
    "totalProductos": 2
  }
]
```

### GET /api/punto-venta/estado-caja
**Descripción**: Obtener estado actual de la caja
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "cajaAbierta": true,
  "montoActual": 1250.75,
  "ventasDelDia": 15,
  "ultimaApertura": "2026-01-28T08:00:00Z"
}
```

---

## 💰 CAJA - Gestión de Caja

### GET /api/caja/estado-actual
**Descripción**: Obtener estado detallado de la caja actual
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "cajaAbierta": true,
  "registro": {
    "id": 1,
    "montoInicial": 500.00,
    "montoActual": 1250.75,
    "fechaApertura": "2026-01-28T08:00:00Z",
    "notasApertura": "Apertura normal",
    "horasAbierta": 7.5
  },
  "resumenDelDia": {
    "ingresos": 750.75,
    "egresos": 0.00,
    "totalEsperado": 1250.75,
    "ventas": {
      "total": 15,
      "efectivo": {
        "cantidad": 10,
        "monto": 650.25
      },
      "tarjeta": {
        "cantidad": 3,
        "monto": 85.50
      },
      "qr": {
        "cantidad": 1,
        "monto": 15.00
      },
      "transferencia": {
        "cantidad": 1,
        "monto": 0.00
      }
    }
  }
}
```

### POST /api/caja/abrir-caja
**Descripción**: Abrir una nueva caja
**Requiere**: Autenticación

**Request Body**:
```json
{
  "montoInicial": 500.00,
  "notas": "Apertura normal del día"
}
```

**Response (200)**:
```json
{
  "message": "Caja abierta exitosamente",
  "cajaId": 1,
  "montoInicial": 500.00,
  "fechaApertura": "2026-01-28T08:00:00Z"
}
```

### POST /api/caja/cerrar-caja
**Descripción**: Cerrar la caja actual
**Requiere**: Autenticación + Rol Encargado o superior

**Request Body**:
```json
{
  "montoFinal": 1245.25,
  "notas": "Cierre normal, diferencia por redondeos"
}
```

**Response (200)**:
```json
{
  "message": "Caja cerrada exitosamente",
  "resumenCierre": {
    "montoInicial": 500.00,
    "montoEsperado": 1250.75,
    "montoReal": 1245.25,
    "diferencia": -5.50,
    "fechaApertura": "2026-01-28T08:00:00Z",
    "fechaCierre": "2026-01-28T18:00:00Z",
    "tiempoAbierto": 10.0
  }
}
```

### POST /api/caja/registrar-movimiento
**Descripción**: Registrar un movimiento manual en la caja
**Requiere**: Autenticación + Rol Encargado o superior

**Request Body**:
```json
{
  "tipo": "Egreso",
  "monto": 50.00,
  "descripcion": "Compra de suministros",
  "referencia": "COMP-001"
}
```

**Response (200)**:
```json
{
  "message": "Movimiento registrado exitosamente",
  "movimiento": {
    "id": 5,
    "tipo": "Egreso",
    "monto": 50.00,
    "descripcion": "Compra de suministros",
    "fechaMovimiento": "2026-01-28T14:30:00Z",
    "nuevoMontoCaja": 1200.75
  }
}
```

### GET /api/caja/movimientos
**Descripción**: Obtener historial de movimientos de caja
**Requiere**: Autenticación + Rol Encargado o superior

**Query Parameters**:
- `fechaInicio` (datetime, opcional): Fecha de inicio del filtro
- `fechaFin` (datetime, opcional): Fecha de fin del filtro
- `tipo` (string, opcional): Tipo de movimiento (Ingreso, Egreso, Venta, etc.)

**Response (200)**:
```json
[
  {
    "id": 1,
    "tipo": "MontoInicial",
    "monto": 500.00,
    "descripcion": "Apertura de caja",
    "fechaMovimiento": "2026-01-28T08:00:00Z",
    "referencia": "Apertura-1",
    "ventaId": null
  },
  {
    "id": 2,
    "tipo": "Venta",
    "monto": 85.49,
    "descripcion": "Venta #001",
    "fechaMovimiento": "2026-01-28T09:15:00Z",
    "referencia": "001",
    "ventaId": 1
  }
]
```

---

## 👥 CLIENTES - Gestión de Clientes

### GET /api/clientes
**Descripción**: Listar clientes con filtros y paginación
**Requiere**: Autenticación

**Query Parameters**:
- `buscar` (string, opcional): Búsqueda por nombres, apellidos, teléfono o email
- `activo` (bool, opcional, default: true): Estado del cliente
- `pagina` (int, opcional, default: 1): Número de página
- `tamanoPagina` (int, opcional, default: 20): Elementos por página

**Response (200)**:
```json
{
  "clientes": [
    {
      "id": 1,
      "nombres": "Juan Carlos",
      "apellidos": "Pérez García",
      "nombreCompleto": "Juan Carlos Pérez García",
      "telefono": "987654321",
      "correoElectronico": "juan.perez@email.com",
      "direccion": "Av. Principal 123",
      "activo": true,
      "fechaCreacion": "2024-01-15T00:00:00Z",
      "totalCompras": 15,
      "montoTotalCompras": 1250.75,
      "ultimaCompra": "2026-01-28T10:30:00Z"
    }
  ],
  "total": 50,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 3
}
```

### GET /api/clientes/estadisticas
**Descripción**: Obtener estadísticas generales de clientes
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "totalClientes": 50,
  "clientesActivos": 35,
  "totalCompras": 500,
  "facturacionTotal": 15750.25,
  "ticketPromedio": 31.50,
  "topClientes": [
    {
      "id": 1,
      "nombre": "Juan Carlos Pérez García",
      "totalCompras": 15,
      "montoTotal": 1250.75
    }
  ],
  "tasaRetencion": 70.0
}
```

### GET /api/clientes/{id}
**Descripción**: Obtener un cliente específico
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "id": 1,
  "nombres": "Juan Carlos",
  "apellidos": "Pérez García",
  "nombreCompleto": "Juan Carlos Pérez García",
  "telefono": "987654321",
  "correoElectronico": "juan.perez@email.com",
  "direccion": "Av. Principal 123",
  "activo": true,
  "fechaCreacion": "2024-01-15T00:00:00Z",
  "totalCompras": 15,
  "montoTotalCompras": 1250.75,
  "ultimaCompra": "2026-01-28T10:30:00Z"
}
```

### POST /api/clientes
**Descripción**: Crear un nuevo cliente
**Requiere**: Autenticación

**Request Body**:
```json
{
  "nombres": "María Elena",
  "apellidos": "González López",
  "telefono": "976543210",
  "correoElectronico": "maria.gonzalez@email.com",
  "direccion": "Calle Secundaria 456"
}
```

**Response (201)**:
```json
{
  "id": 2,
  "message": "Cliente creado exitosamente",
  "cliente": {
    "id": 2,
    "nombreCompleto": "María Elena González López",
    "telefono": "976543210",
    "correoElectronico": "maria.gonzalez@email.com"
  }
}
```

### PUT /api/clientes/{id}
**Descripción**: Actualizar un cliente existente
**Requiere**: Autenticación

**Request Body**:
```json
{
  "nombres": "María Elena",
  "apellidos": "González López",
  "telefono": "976543210",
  "correoElectronico": "maria.gonzalez@email.com",
  "direccion": "Nueva Dirección 789",
  "activo": true
}
```

**Response (200)**:
```json
{
  "message": "Cliente actualizado exitosamente"
}
```

### DELETE /api/clientes/{id}
**Descripción**: Desactivar un cliente (soft delete)
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "message": "Cliente desactivado exitosamente"
}
```

### GET /api/clientes/{id}/historial-compras
**Descripción**: Obtener historial de compras de un cliente
**Requiere**: Autenticación

**Query Parameters**:
- `pagina` (int, opcional, default: 1): Número de página
- `tamanoPagina` (int, opcional, default: 10): Elementos por página

**Response (200)**:
```json
{
  "compras": [
    {
      "id": 1,
      "numeroVenta": "001",
      "fecha": "2026-01-28T15:30:00Z",
      "total": 85.49,
      "metodoPago": "Efectivo",
      "productos": [
        {
          "nombre": "Producto Ejemplo",
          "cantidad": 2,
          "precio": 29.99
        }
      ],
      "totalProductos": 2
    }
  ],
  "total": 15,
  "pagina": 1,
  "tamanoPagina": 10,
  "totalPaginas": 2
}
```

---

## 📊 INVENTARIO - Gestión de Inventario

### GET /api/inventario/stock-general
**Descripción**: Obtener estado general del inventario
**Requiere**: Autenticación

**Query Parameters**:
- `filtro` (string, opcional, default: "todos"): "todos", "stock-bajo", "sin-stock"
- `buscar` (string, opcional): Búsqueda por nombre o código
- `pagina` (int, opcional, default: 1): Número de página
- `tamanoPagina` (int, opcional, default: 20): Elementos por página

**Response (200)**:
```json
{
  "productos": [
    {
      "id": 1,
      "codigo": "PROD001",
      "nombre": "Producto Ejemplo",
      "categoria": "Categoría Ejemplo",
      "tallas": ["S", "M", "L"],
      "colores": ["Azul", "Rojo"],
      "inventarioActual": 150,
      "inventarioMinimo": 10,
      "estado": "OK",
      "precio": 29.99,
      "valorTotal": 4498.50
    }
  ],
  "total": 50,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 3
}
```

### GET /api/inventario/resumen
**Descripción**: Obtener resumen del inventario
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "totalSKUs": 50,
  "unidadesTotales": 2500,
  "stockBajo": 5,
  "sinStock": 2,
  "valorTotalInventario": 75000.00,
  "alertas": {
    "stockBajo": true,
    "sinStock": true
  }
}
```

### GET /api/inventario/stock-bajo
**Descripción**: Obtener productos con stock bajo
**Requiere**: Autenticación

**Response (200)**:
```json
[
  {
    "id": 5,
    "codigo": "PROD005",
    "nombre": "Producto Stock Bajo",
    "categoria": "Categoría Ejemplo",
    "inventarioActual": 3,
    "inventarioMinimo": 10,
    "diferencia": 7,
    "precio": 45.00,
    "tallas": ["M", "L"],
    "colores": ["Verde"]
  }
]
```

### POST /api/inventario/registrar-ingreso
**Descripción**: Registrar ingreso de mercancía
**Requiere**: Autenticación

**Request Body**:
```json
{
  "productoId": 1,
  "cantidad": 50,
  "motivo": "Compra a proveedor"
}
```

**Response (200)**:
```json
{
  "message": "Ingreso registrado exitosamente",
  "nuevoInventario": 200,
  "movimiento": {
    "productoId": 1,
    "productoNombre": "Producto Ejemplo",
    "tipo": "Ingreso",
    "cantidad": 50,
    "motivo": "Compra a proveedor",
    "fecha": "2026-01-28T16:30:00Z",
    "inventarioAnterior": 150,
    "inventarioNuevo": 200
  }
}
```

### POST /api/inventario/ajustar-stock
**Descripción**: Ajustar stock manualmente
**Requiere**: Autenticación

**Request Body**:
```json
{
  "productoId": 1,
  "nuevoInventario": 175,
  "motivo": "Ajuste por inventario físico"
}
```

**Response (200)**:
```json
{
  "message": "Stock ajustado exitosamente",
  "ajuste": {
    "productoId": 1,
    "productoNombre": "Producto Ejemplo",
    "inventarioAnterior": 200,
    "nuevoInventario": 175,
    "diferencia": -25,
    "motivo": "Ajuste por inventario físico",
    "fecha": "2026-01-28T17:00:00Z"
  }
}
```

---

## 📈 TABLERO - Dashboard

### GET /api/tablero/resumen-general
**Descripción**: Obtener resumen general para el dashboard
**Requiere**: Autenticación

**Response (200)**:
```json
{
  "ventasHoy": {
    "cantidad": 15,
    "total": 750.75
  },
  "ventasMes": {
    "cantidad": 340,
    "total": 12500.00,
    "promedioDiario": 446.43
  },
  "inventario": {
    "productosStockBajo": 5,
    "alertaStockBajo": true
  },
  "clientes": {
    "activos": 35
  }
}
```

### GET /api/tablero/metricas-ventas
**Descripción**: Obtener métricas de ventas por periodo
**Requiere**: Autenticación

**Query Parameters**:
- `dias` (int, opcional, default: 7): Número de días hacia atrás

**Response (200)**:
```json
{
  "periodo": {
    "dias": 7,
    "fechaInicio": "2026-01-21T00:00:00Z",
    "fechaFin": "2026-01-27T00:00:00Z"
  },
  "metricas": {
    "totalVentas": 85,
    "ingresosTotales": 3250.75,
    "ticketPromedio": 38.24,
    "promedioPorDia": 464.39
  },
  "metodosPago": {
    "efectivo": {
      "metodo": "Efectivo",
      "cantidad": 60,
      "monto": 2100.50,
      "porcentaje": 64.6
    },
    "tarjeta": {
      "metodo": "Tarjeta",
      "cantidad": 20,
      "monto": 950.25,
      "porcentaje": 29.2
    },
    "qr": {
      "metodo": "QR",
      "cantidad": 3,
      "monto": 125.00,
      "porcentaje": 3.8
    },
    "transferencia": {
      "metodo": "Transferencia",
      "cantidad": 2,
      "monto": 75.00,
      "porcentaje": 2.3
    },
    "desglose": [...]
  },
  "ventasPorDia": [
    {
      "fecha": "2026-01-21T00:00:00Z",
      "cantidad": 12,
      "total": 456.75
    }
  ]
}
```

### GET /api/tablero/productos-mas-vendidos
**Descripción**: Obtener productos más vendidos
**Requiere**: Autenticación

**Query Parameters**:
- `dias` (int, opcional, default: 30): Periodo en días
- `limite` (int, opcional, default: 10): Número de productos

**Response (200)**:
```json
[
  {
    "productoId": 1,
    "nombre": "Producto Ejemplo",
    "codigo": "PROD001",
    "categoria": "Categoría Ejemplo",
    "cantidadVendida": 45,
    "totalVentas": 30,
    "ingresoTotal": 1348.55,
    "precioPromedio": 29.97
  }
]
```

### GET /api/tablero/ventas-por-periodo
**Descripción**: Obtener ventas agrupadas por periodo
**Requiere**: Autenticación

**Query Parameters**:
- `periodo` (string, opcional, default: "semana"): "dia", "semana", "mes"

**Response (200)**:
```json
{
  "datos": [
    {
      "periodo": "21/01",
      "ventas": 12,
      "total": 456.75
    },
    {
      "periodo": "22/01",
      "ventas": 15,
      "total": 587.30
    }
  ],
  "totales": {
    "ventas": 85,
    "ingresos": 3250.75
  }
}
```

---

## 📋 REPORTES - Reportes y Analytics

### GET /api/reportes/ventas
**Descripción**: Obtener reporte detallado de ventas
**Requiere**: Autenticación + Rol Encargado o superior

**Query Parameters**:
- `fechaInicio` (datetime, opcional): Fecha de inicio (default: hace 30 días)
- `fechaFin` (datetime, opcional): Fecha de fin (default: hoy)

**Response (200)**:
```json
{
  "periodo": {
    "fechaInicio": "2025-12-29T00:00:00Z",
    "fechaFin": "2026-01-27T00:00:00Z"
  },
  "resumen": {
    "totalVentas": 340,
    "ingresosTotales": 12500.75,
    "ticketPromedio": 36.77,
    "promedioPorDia": 416.69
  },
  "metodosPago": {
    "efectivo": 8250.50,
    "tarjeta": 3150.25,
    "qr": 850.00,
    "transferencia": 250.00,
    "porcentajes": [
      {
        "metodoPago": "Efectivo",
        "cantidad": 220,
        "monto": 8250.50,
        "porcentaje": 66.0
      }
    ]
  },
  "ventasPorDia": [
    {
      "fecha": "2026-01-27T00:00:00Z",
      "cantidad": 15,
      "efectivo": 456.75,
      "tarjeta": 185.50,
      "qr": 45.00,
      "transferencia": 0.00,
      "total": 687.25
    }
  ],
  "ventas": [
    {
      "id": 1,
      "numeroVenta": "001",
      "fecha": "2026-01-28T15:30:00Z",
      "cliente": "Juan Carlos Pérez García",
      "total": 85.49,
      "metodoPago": "Efectivo",
      "productos": 3,
      "unidades": 5
    }
  ]
}
```

### GET /api/reportes/productos
**Descripción**: Obtener reporte de productos más vendidos
**Requiere**: Autenticación + Rol Encargado o superior

**Query Parameters**:
- `fechaInicio` (datetime, opcional): Fecha de inicio (default: hace 30 días)
- `fechaFin` (datetime, opcional): Fecha de fin (default: hoy)

**Response (200)**:
```json
{
  "periodo": {
    "fechaInicio": "2025-12-29T00:00:00Z",
    "fechaFin": "2026-01-27T00:00:00Z"
  },
  "productosMasVendidos": [
    {
      "productoId": 1,
      "nombre": "Producto Ejemplo",
      "codigo": "PROD001",
      "cantidadVendida": 125,
      "totalVentas": 85,
      "ingresoTotal": 3748.75
    }
  ],
  "ventasPorCategoria": [
    {
      "categoriaId": 1,
      "categoria": "Categoría Ejemplo",
      "cantidadVendida": 250,
      "totalVentas": 180,
      "ingresoTotal": 7500.00
    }
  ],
  "resumen": {
    "totalProductosVendidos": 850,
    "totalTransacciones": 340,
    "ingresoTotal": 12500.75
  }
}
```

### GET /api/reportes/inventario
**Descripción**: Obtener reporte de inventario
**Requiere**: Autenticación + Rol Encargado o superior

**Response (200)**:
```json
{
  "stockGeneral": [
    {
      "id": 1,
      "codigo": "PROD001",
      "nombre": "Producto Ejemplo",
      "categoria": "Categoría Ejemplo",
      "inventarioActual": 150,
      "inventarioMinimo": 10,
      "precio": 29.99,
      "valorInventario": 4498.50,
      "estado": "OK"
    }
  ],
  "resumen": {
    "totalProductos": 50,
    "unidadesTotales": 2500,
    "valorTotalInventario": 75000.00,
    "productosStockBajo": 5,
    "productosSinStock": 2,
    "promedioValorPorProducto": 1500.00
  },
  "stockPorCategoria": [
    {
      "categoria": "Categoría Ejemplo",
      "totalProductos": 25,
      "unidadesTotales": 1250,
      "valorTotal": 37500.00
    }
  ]
}
```

### GET /api/reportes/clientes
**Descripción**: Obtener reporte de clientes
**Requiere**: Autenticación + Rol Encargado o superior

**Query Parameters**:
- `fechaInicio` (datetime, opcional): Fecha de inicio para las compras
- `fechaFin` (datetime, opcional): Fecha de fin para las compras

**Response (200)**:
```json
{
  "clientesTop": [
    {
      "id": 1,
      "nombre": "Juan Carlos Pérez García",
      "totalCompras": 15,
      "montoTotal": 1250.75,
      "ultimaCompra": "2026-01-28T10:30:00Z",
      "frecuencia": "Semanal"
    }
  ],
  "segmentacion": {
    "nuevos": 12,
    "frecuentes": 25,
    "inactivos": 13
  },
  "metricas": {
    "totalClientes": 50,
    "clientesActivos": 35,
    "ticketPromedioPorCliente": 35.74,
    "frecuenciaPromedio": 6.8
  }
}
```

---

## ⚙️ CONFIGURACIÓN - Administración

### GET /api/configuracion/datos-tienda
**Descripción**: Obtener datos de la tienda
**Requiere**: Autenticación + Rol Administrador

**Response (200)**:
```json
{
  "id": 1,
  "nombreTienda": "Mi Tienda",
  "direccion": "Calle Principal 123",
  "ruc": "20123456789",
  "telefono": "987654321",
  "correoElectronico": "contacto@mitienda.com",
  "fechaActualizacion": "2026-01-28T10:00:00Z"
}
```

### PUT /api/configuracion/datos-tienda
**Descripción**: Actualizar datos de la tienda
**Requiere**: Autenticación + Rol Administrador

**Request Body**:
```json
{
  "nombreTienda": "Mi Tienda Actualizada",
  "direccion": "Nueva Dirección 456",
  "ruc": "20123456789",
  "telefono": "976543210",
  "correoElectronico": "nuevo@mitienda.com"
}
```

**Response (200)**:
```json
{
  "message": "Datos de tienda actualizados exitosamente"
}
```

### GET /api/configuracion/usuarios
**Descripción**: Listar todos los usuarios del sistema
**Requiere**: Autenticación + Rol Administrador

**Response (200)**:
```json
[
  {
    "id": 1,
    "nombreUsuario": "admin",
    "nombreCompleto": "Administrador Sistema",
    "correoElectronico": "admin@mitienda.com",
    "rol": "Administrador",
    "activo": true,
    "fechaRegistro": "2024-01-01T00:00:00Z",
    "ultimoAcceso": "2026-01-28T12:30:00Z"
  }
]
```

### GET /api/configuracion/usuarios/{id}
**Descripción**: Obtener un usuario específico
**Requiere**: Autenticación + Rol Administrador

**Response (200)**:
```json
{
  "id": 1,
  "nombreUsuario": "admin",
  "nombreCompleto": "Administrador Sistema",
  "correoElectronico": "admin@mitienda.com",
  "rol": "Administrador",
  "activo": true,
  "fechaRegistro": "2024-01-01T00:00:00Z",
  "ultimoAcceso": "2026-01-28T12:30:00Z"
}
```

### POST /api/configuracion/usuarios
**Descripción**: Crear un nuevo usuario
**Requiere**: Autenticación + Rol Administrador

**Request Body**:
```json
{
  "nombreUsuario": "nuevo_usuario",
  "nombreCompleto": "Nuevo Usuario",
  "correoElectronico": "nuevo@mitienda.com",
  "contrasena": "contraseñaSegura123",
  "rol": "Cajero"
}
```

**Response (201)**:
```json
{
  "id": 2,
  "message": "Usuario creado exitosamente"
}
```

### PUT /api/configuracion/usuarios/{id}
**Descripción**: Actualizar un usuario existente
**Requiere**: Autenticación + Rol Administrador

**Request Body**:
```json
{
  "id": 2,
  "nombreUsuario": "usuario_actualizado",
  "nombreCompleto": "Usuario Actualizado",
  "correoElectronico": "actualizado@mitienda.com",
  "rol": "Encargado",
  "activo": true
}
```

**Response (200)**:
```json
{
  "message": "Usuario actualizado exitosamente"
}
```

### DELETE /api/configuracion/usuarios/{id}
**Descripción**: Desactivar un usuario (soft delete)
**Requiere**: Autenticación + Rol Administrador

**Response (200)**:
```json
{
  "message": "Usuario desactivado exitosamente"
}
```

### GET /api/configuracion/parametros-sistema
**Descripción**: Obtener parámetros del sistema
**Requiere**: Autenticación + Rol Administrador

**Response (200)**:
```json
{
  "monedaDefecto": "PEN",
  "impuestoPorcentaje": 18.0,
  "formatoFecha": "dd/MM/yyyy",
  "formatoHora": "HH:mm",
  "decimalesPrecio": 2,
  "stockMinimoAlerta": true,
  "impresionAutomatica": false,
  "backupAutomatico": true
}
```

### PUT /api/configuracion/parametros-sistema
**Descripción**: Actualizar parámetros del sistema
**Requiere**: Autenticación + Rol Administrador

**Request Body**:
```json
{
  "monedaDefecto": "PEN",
  "impuestoPorcentaje": 18.0,
  "formatoFecha": "dd/MM/yyyy",
  "formatoHora": "HH:mm",
  "decimalesPrecio": 2,
  "stockMinimoAlerta": true,
  "impresionAutomatica": true,
  "backupAutomatico": true
}
```

**Response (200)**:
```json
{
  "message": "Parámetros del sistema actualizados exitosamente"
}
```

---

## 🔧 CÓDIGOS DE ERROR COMUNES

### Códigos de Estado HTTP
- `200` - OK: Operación exitosa
- `201` - Created: Recurso creado exitosamente
- `400` - Bad Request: Solicitud inválida
- `401` - Unauthorized: No autenticado
- `403` - Forbidden: Sin permisos suficientes
- `404` - Not Found: Recurso no encontrado
- `409` - Conflict: Conflicto (ej. duplicados)
- `422` - Unprocessable Entity: Error de validación
- `500` - Internal Server Error: Error interno del servidor

### Estructura de Errores
```json
{
  "message": "Descripción del error",
  "errors": {
    "campo": ["Error específico del campo"]
  },
  "timestamp": "2026-01-28T15:30:00Z"
}
```

### Errores de Validación
```json
{
  "message": "Error de validación",
  "errors": {
    "nombreUsuario": ["El nombre de usuario es requerido"],
    "contrasena": ["La contraseña debe tener al menos 6 caracteres"]
  }
}
```

---

## 📝 ENUMERACIONES Y CONSTANTES

### MetodoPago
- `Efectivo`: 1
- `Tarjeta`: 2
- `QR`: 3
- `Transferencia`: 4

### EstadoVenta
- `Pendiente`: 1
- `Completada`: 2
- `Cancelada`: 3

### RolUsuario
- `Administrador`: 1
- `Encargado`: 2
- `Cajero`: 3

### TipoMovimiento
- `MontoInicial`: 1
- `Venta`: 2
- `Ingreso`: 3
- `Egreso`: 4
- `Cierre`: 5

---

## 🔒 PERMISOS POR ROL

### Administrador
- Acceso completo a todas las funcionalidades
- Gestión de usuarios y configuración del sistema
- Visualización de todos los reportes

### Encargado
- Gestión de productos y categorías
- Cierre de caja y movimientos manuales
- Visualización de reportes de ventas y productos
- Gestión de clientes

### Cajero
- Realización de ventas
- Consulta de productos y clientes
- Apertura de caja (solo si no hay una abierta)
- Visualización básica del dashboard

---

## 🚀 NOTAS DE IMPLEMENTACIÓN

1. **Autenticación**: Todos los endpoints (excepto `/auth/login`) requieren el header `Authorization: Bearer {token}`

2. **Paginación**: Los endpoints que retornan listas incluyen paginación automática con los parámetros estándar `pagina` y `tamanoPagina`

3. **Filtros de Fecha**: Usar formato ISO 8601 para las fechas: `YYYY-MM-DDTHH:mm:ssZ`

4. **Búsquedas**: Las búsquedas son case-insensitive y utilizan LIKE para coincidencias parciales

5. **Soft Delete**: Los registros no se eliminan físicamente, se marcan como inactivos

6. **Validaciones**: Todos los campos requeridos están validados en el backend con mensajes descriptivos

7. **Moneda**: El sistema maneja precios en formato decimal con 2 decimales para PEN (Soles Peruanos)

8. **Stock**: Las actualizaciones de inventario son automáticas durante las ventas

9. **Caja**: Solo puede haber una caja abierta a la vez en el sistema

10. **Reportes**: Los reportes incluyen filtros de fecha flexibles y datos agregados para análisis