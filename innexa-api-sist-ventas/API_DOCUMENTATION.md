# Documentación API - Sistema POS Innexa

## Información General
- **URL Base**: `http://localhost:5295`
- **Base de datos**: MySQL (db_innexa_pos)
- **Autenticación**: No implementada (pendiente JWT)
- **Formato de respuesta**: JSON
- **Charset**: UTF-8

---

## 📦 1. PRODUCTOS CONTROLLER
**Ruta base**: `/api/productos`

### 1.1 Listar Productos
**GET** `/api/productos`

**Parámetros de consulta:**
- `buscar` (string, opcional): Buscar por código o nombre
- `categoriaId` (int, opcional): Filtrar por categoría
- `activo` (bool, opcional): Filtrar por estado activo
- `pagina` (int, default: 1): Número de página
- `tamanoPagina` (int, default: 20): Elementos por página

**Uso en Frontend:**
- **Pantalla principal de productos**: Mostrar catálogo completo con paginación
- **Buscador de productos**: Búsqueda en tiempo real mientras el usuario escribe
- **Filtros por categoría**: Dropdown de categorías para filtrar productos
- **Point of Sale**: Búsqueda rápida de productos durante venta

**Respuesta esperada:**
```json
{
  "productos": [
    {
      "id": 1,
      "codigo": "CAB-001",
      "nombre": "Camisa Lino Blanca",
      "descripcion": "Camisa de lino blanca para caballero",
      "precio": 285.00,
      "inventario": 15,
      "inventarioMinimo": 5,
      "categoria": "Caballero",
      "activo": true,
      "tallas": ["S", "M", "L", "XL"],
      "colores": ["Blanco", "Azul"]
    }
  ],
  "total": 100,
  "pagina": 1,
  "tamanoPagina": 20,
  "totalPaginas": 5
}
```

### 1.2 Obtener Producto por ID
**GET** `/api/productos/{id}`

**Uso en Frontend:**
- **Modal de detalles**: Ver información completa del producto
- **Formulario de edición**: Cargar datos existentes para modificar
- **Vista de producto**: Página de detalle individual

### 1.3 Crear Producto
**POST** `/api/productos`

**Body:**
```json
{
  "codigo": "NEW-001",
  "nombre": "Nuevo Producto",
  "descripcion": "Descripción del producto",
  "precio": 150.00,
  "inventario": 50,
  "inventarioMinimo": 10,
  "categoriaId": 1,
  "tallas": ["S", "M", "L"],
  "colores": ["Rojo", "Azul"],
  "activo": true
}
```

**Uso en Frontend:**
- **Formulario "Agregar Producto"**: Modal o página para crear nuevos productos
- **Importación masiva**: Crear productos desde archivo CSV/Excel
- **Quick Add**: Formulario rápido durante inventario

### 1.4 Actualizar Producto
**PUT** `/api/productos/{id}`

**Uso en Frontend:**
- **Formulario de edición**: Modificar productos existentes
- **Actualización de precios**: Cambios masivos de precios
- **Gestión de inventario**: Ajustar cantidades disponibles

### 1.5 Eliminar Producto
**DELETE** `/api/productos/{id}`

**Uso en Frontend:**
- **Botón eliminar**: Confirmación con modal antes de eliminar
- **Gestión de productos**: Eliminar productos descontinuados

### 1.6 Buscar por Código de Barras
**GET** `/api/productos/buscar-codigo-barras?codigo={codigo}`

**Uso en Frontend:**
- **Scanner de códigos**: Integración con lector de códigos de barras
- **Point of Sale**: Búsqueda instantánea al escanear producto

### 1.7 Gestionar Categorías
**GET** `/api/productos/categorias` - Listar categorías
**POST** `/api/productos/categorias` - Crear categoría
**PUT** `/api/productos/categorias/{id}` - Actualizar categoría
**DELETE** `/api/productos/categorias/{id}` - Eliminar categoría

**Uso en Frontend:**
- **Gestión de categorías**: CRUD completo de categorías
- **Dropdown de categorías**: Selector en formularios de productos

---

## 📊 2. INVENTARIO CONTROLLER
**Ruta base**: `/api/inventario`

### 2.1 Resumen de Inventario
**GET** `/api/inventario/resumen`

**Uso en Frontend:**
- **Dashboard principal**: Tarjetas con estadísticas de inventario
- **Alertas**: Notificaciones de stock bajo automáticas

**Respuesta esperada:**
```json
{
  "totalProductos": 150,
  "valorTotalInventario": 45000.00,
  "productosStockBajo": 12,
  "productosAgotados": 3
}
```

### 2.2 Productos con Stock Bajo
**GET** `/api/inventario/stock-bajo`

**Uso en Frontend:**
- **Panel de alertas**: Lista de productos que necesitan reabastecimiento
- **Reportes de compra**: Generar órdenes de compra automáticas

### 2.3 Movimientos de Inventario
**GET** `/api/inventario/movimientos`

**Parámetros:**
- `fechaInicio`, `fechaFin`: Rango de fechas
- `tipoMovimiento`: Entrada, Salida, Ajuste
- `productoId`: Filtrar por producto específico

**Uso en Frontend:**
- **Historial de movimientos**: Auditoría completa de cambios en inventario
- **Reportes de movimientos**: Exportar historial para análisis

### 2.4 Registrar Movimiento
**POST** `/api/inventario/movimientos`

**Body:**
```json
{
  "productoId": 1,
  "tipoMovimiento": 1,
  "cantidad": 10,
  "motivo": "Reabastecimiento",
  "referencia": "ORD-001"
}
```

**Uso en Frontend:**
- **Formulario de entrada**: Registrar mercancía recibida
- **Ajustes de inventario**: Correcciones por diferencias físicas
- **Devoluciones**: Registrar productos devueltos

### 2.5 Ajustar Stock
**PUT** `/api/inventario/ajustar-stock`

**Uso en Frontend:**
- **Inventario físico**: Ajustar cantidades después de conteo físico
- **Correcciones**: Ajustes por mermas, daños, etc.

---

## 💰 3. CAJA CONTROLLER
**Ruta base**: `/api/caja`

### 3.1 Estado Actual de Caja
**GET** `/api/caja/estado`

**Uso en Frontend:**
- **Panel principal de caja**: Mostrar monto actual y estado
- **Header de POS**: Indicador siempre visible del estado de caja

**Respuesta esperada:**
```json
{
  "registroId": 1,
  "montoInicial": 2000.00,
  "montoActual": 2745.50,
  "abierta": true,
  "fechaApertura": "2026-01-15T08:51:00",
  "ingresosTotales": 850.00,
  "egresosTotales": 104.50
}
```

### 3.2 Abrir Caja
**POST** `/api/caja/abrir`

**Body:**
```json
{
  "montoInicial": 2000.00,
  "notas": "Apertura de caja del día"
}
```

**Uso en Frontend:**
- **Modal de apertura**: Al iniciar el día de trabajo
- **Proceso de login**: Parte del flujo de inicio de sesión del cajero

### 3.3 Cerrar Caja
**POST** `/api/caja/cerrar`

**Body:**
```json
{
  "montoCierre": 2641.00,
  "notas": "Cierre del día, diferencia mínima"
}
```

**Uso en Frontend:**
- **Modal de cierre**: Al final del día con resumen completo
- **Reporte de cierre**: Mostrar diferencias y totales del día

### 3.4 Registrar Movimiento de Caja
**POST** `/api/caja/movimientos`

**Body:**
```json
{
  "tipo": 2,
  "monto": 50.00,
  "descripcion": "Pago de servicios",
  "referencia": "SERV-001"
}
```

**Uso en Frontend:**
- **Registro de gastos**: Formulario para gastos del negocio
- **Ingresos extra**: Registrar ingresos no relacionados con ventas
- **Pagos a proveedores**: Registro de egresos

### 3.5 Movimientos del Día
**GET** `/api/caja/movimientos-dia`

**Uso en Frontend:**
- **Reporte diario**: Lista detallada de todos los movimientos
- **Auditoría**: Revisión de transacciones del día

---

## 👥 4. CLIENTES CONTROLLER
**Ruta base**: `/api/clientes`

### 4.1 Listar Clientes
**GET** `/api/clientes`

**Parámetros:**
- `buscar`: Buscar por nombre, apellido o teléfono
- `activo`: Filtrar clientes activos/inactivos
- `pagina`, `tamanoPagina`: Paginación

**Uso en Frontend:**
- **Base de datos de clientes**: Lista completa con búsqueda
- **Selector en ventas**: Dropdown para asignar cliente a venta
- **CRM básico**: Gestión de relaciones con clientes

**Respuesta esperada:**
```json
{
  "clientes": [
    {
      "id": 1,
      "nombres": "Juan",
      "apellidos": "Pérez García",
      "nombreCompleto": "Juan Pérez García",
      "telefono": "555-1234",
      "correoElectronico": "juan@email.com",
      "direccion": "Calle Principal 123",
      "activo": true,
      "totalCompras": 5,
      "montoTotalCompras": 1250.00,
      "ultimaCompra": "2026-01-15T14:35:00"
    }
  ]
}
```

### 4.2 Crear Cliente
**POST** `/api/clientes`

**Uso en Frontend:**
- **Modal "Nuevo Cliente"**: Durante el proceso de venta
- **Formulario de registro**: Página dedicada para registrar clientes
- **Quick Add**: Formulario rápido con datos mínimos

### 4.3 Actualizar Cliente
**PUT** `/api/clientes/{id}`

**Uso en Frontend:**
- **Perfil de cliente**: Edición completa de datos
- **Actualización rápida**: Modificar datos desde lista de clientes

### 4.4 Historial de Compras
**GET** `/api/clientes/{id}/historial-compras`

**Uso en Frontend:**
- **Historial de cliente**: Ver todas las compras anteriores
- **Análisis de cliente**: Patrones de compra y preferencias

---

## 📈 5. REPORTES CONTROLLER
**Ruta base**: `/api/reportes`

### 5.1 Reporte de Ventas
**GET** `/api/reportes/ventas`

**Parámetros:**
- `fechaInicio`, `fechaFin`: Rango de fechas
- `clienteId`: Ventas específicas de un cliente
- `metodoPago`: Filtrar por método de pago

**Uso en Frontend:**
- **Dashboard de ventas**: Gráficos y estadísticas
- **Reportes gerenciales**: Análisis de rendimiento
- **Exportar a Excel**: Informes para contabilidad

### 5.2 Productos Más Vendidos
**GET** `/api/reportes/productos-mas-vendidos`

**Uso en Frontend:**
- **Dashboard de productos**: Identificar productos estrella
- **Decisiones de compra**: Qué productos reabastecer prioritariamente
- **Análisis de tendencias**: Productos con mayor rotación

### 5.3 Reporte de Inventario
**GET** `/api/reportes/inventario`

**Uso en Frontend:**
- **Reporte de stock**: Estado actual de todos los productos
- **Valorización**: Valor total del inventario
- **Control de stock**: Productos que necesitan atención

### 5.4 Ventas por Categoría
**GET** `/api/reportes/ventas-por-categoria`

**Uso en Frontend:**
- **Gráfico de pastel**: Distribución de ventas por categoría
- **Análisis de rendimiento**: Qué categorías venden más
- **Planificación**: Enfocar esfuerzos en categorías rentables

---

## ⚙️ 6. CONFIGURACIÓN CONTROLLER
**Ruta base**: `/api/configuracion`

### 6.1 Datos de la Tienda
**GET** `/api/configuracion/tienda`
**PUT** `/api/configuracion/tienda`

**Uso en Frontend:**
- **Configuración general**: Formulario con datos básicos de la tienda
- **Facturas y recibos**: Información para documentos de venta
- **Personalización**: Logo y datos de contacto

### 6.2 Gestión de Usuarios
**GET** `/api/configuracion/usuarios`
**POST** `/api/configuracion/usuarios`
**PUT** `/api/configuracion/usuarios/{id}`
**DELETE** `/api/configuracion/usuarios/{id}`

**Uso en Frontend:**
- **Administración de usuarios**: CRUD completo de usuarios del sistema
- **Control de acceso**: Asignar roles y permisos
- **Gestión de personal**: Alta/baja de empleados

### 6.3 Backup de Base de Datos
**POST** `/api/configuracion/backup`

**Uso en Frontend:**
- **Configuración avanzada**: Botón para generar respaldo
- **Mantenimiento**: Tareas administrativas del sistema

### 6.4 Configuración de Impresora
**GET** `/api/configuracion/impresora`
**PUT** `/api/configuracion/impresora`

**Uso en Frontend:**
- **Configuración de hardware**: Ajustes de impresión de recibos
- **Pruebas de impresión**: Verificar configuración correcta

---

## 📊 7. TABLERO (DASHBOARD) CONTROLLER
**Ruta base**: `/api/tablero`

### 7.1 Resumen General
**GET** `/api/tablero/resumen`

**Uso en Frontend:**
- **Dashboard principal**: Tarjetas con métricas clave del día
- **Pantalla principal**: Primera vista al abrir la aplicación

**Respuesta esperada:**
```json
{
  "ventasHoy": {
    "cantidad": 25,
    "total": 3450.00
  },
  "clientesAtendidos": 18,
  "productosBajoStock": 5,
  "cajaActual": 2745.50,
  "metaDiaria": 4000.00,
  "porcentajeMetaAlcanzado": 86.25
}
```

### 7.2 Ventas del Día por Horas
**GET** `/api/tablero/ventas-por-horas`

**Uso en Frontend:**
- **Gráfico de barras**: Mostrar picos de venta durante el día
- **Análisis de patrones**: Identificar horas de mayor actividad

### 7.3 Métricas de Productos
**GET** `/api/tablero/metricas-productos`

**Uso en Frontend:**
- **Widgets de productos**: Resumen rápido del inventario
- **Alertas visuales**: Indicadores de productos que requieren atención

### 7.4 Ventas por Período
**GET** `/api/tablero/ventas-periodo`

**Parámetros:**
- `periodo`: "dia", "semana", "mes"

**Uso en Frontend:**
- **Gráfico de líneas**: Tendencias de ventas en el tiempo
- **Comparativas**: Rendimiento actual vs períodos anteriores

---

## 🛒 8. PUNTO DE VENTA CONTROLLER
**Ruta base**: `/api/punto-venta`

### 8.1 Crear Nueva Venta
**POST** `/api/punto-venta/ventas`

**Body:**
```json
{
  "clienteId": 1,
  "productos": [
    {
      "productoId": 1,
      "cantidad": 2,
      "precioUnitario": 285.00,
      "tallaSeleccionada": "M",
      "colorSeleccionado": "Blanco"
    }
  ],
  "metodoPago": 1,
  "porcentajeDescuento": 5.0,
  "montoRecibido": 600.00,
  "notas": "Venta con descuento especial"
}
```

**Uso en Frontend:**
- **Pantalla POS**: Función principal de procesamiento de ventas
- **Carrito de compras**: Confirmar y procesar la venta
- **Interfaz táctil**: Optimizada para dispositivos touch

### 8.2 Cancelar Venta
**PUT** `/api/punto-venta/ventas/{id}/cancelar`

**Uso en Frontend:**
- **Gestión de ventas**: Cancelar ventas erróneas
- **Devoluciones**: Proceso de anulación de transacciones

### 8.3 Obtener Detalles de Venta
**GET** `/api/punto-venta/ventas/{id}`

**Uso en Frontend:**
- **Vista de venta**: Detalles completos de una transacción
- **Reimpresión**: Volver a imprimir recibo
- **Auditoría**: Revisar detalles de ventas específicas

### 8.4 Imprimir Recibo
**GET** `/api/punto-venta/ventas/{id}/recibo`

**Uso en Frontend:**
- **Impresión automática**: Después de completar venta
- **Reimpresión**: Botón para imprimir nuevamente
- **Vista previa**: Mostrar formato del recibo

### 8.5 Procesar Devolución
**POST** `/api/punto-venta/devoluciones`

**Body:**
```json
{
  "ventaOriginalId": 1,
  "productos": [
    {
      "detalleVentaId": 1,
      "cantidadDevolucion": 1,
      "motivo": "Talla incorrecta"
    }
  ],
  "metodoDevolucion": "efectivo"
}
```

**Uso en Frontend:**
- **Proceso de devoluciones**: Interfaz para manejar returns
- **Búsqueda de ventas**: Localizar venta original para devolución

---

## 🔧 CASOS DE USO ESPECÍFICOS EN EL FRONTEND

### Dashboard Principal
- Usar `/api/tablero/resumen` para métricas clave
- Usar `/api/caja/estado` para estado de caja
- Usar `/api/inventario/resumen` para alertas de stock

### Pantalla de Ventas (POS)
- Usar `/api/productos` con búsqueda para encontrar productos
- Usar `/api/clientes` para selector de cliente
- Usar `/api/punto-venta/ventas` para procesar la venta
- Usar `/api/caja/estado` para verificar que la caja esté abierta

### Gestión de Inventario
- Usar `/api/productos` para CRUD de productos
- Usar `/api/inventario/movimientos` para historial
- Usar `/api/inventario/stock-bajo` para alertas

### Reportes y Analytics
- Usar `/api/reportes/ventas` para gráficos de ventas
- Usar `/api/reportes/productos-mas-vendidos` para análisis
- Usar `/api/tablero/ventas-periodo` para tendencias

### Configuración del Sistema
- Usar `/api/configuracion/tienda` para datos básicos
- Usar `/api/configuracion/usuarios` para gestión de personal
- Usar `/api/configuracion/impresora` para configuración de hardware

---

## 📋 NOTAS IMPORTANTES

1. **Paginación**: Todos los endpoints de listado soportan paginación
2. **Búsqueda**: Los filtros de búsqueda son case-insensitive
3. **Fechas**: Formato ISO 8601 (YYYY-MM-DDTHH:mm:ss)
4. **Monedas**: Valores decimales con 2 decimales de precisión
5. **Estados**: Los productos y clientes tienen campo "activo" para soft delete
6. **Validaciones**: Todos los campos requeridos están validados en el servidor

## 🚀 PRÓXIMAS IMPLEMENTACIONES

1. **Autenticación JWT**: Sistema de login y tokens
2. **WebSockets**: Notificaciones en tiempo real
3. **Upload de imágenes**: Para productos y logo de tienda
4. **Exportación de reportes**: PDF, Excel, CSV
5. **API de códigos de barras**: Integración con escáneres
6. **Notificaciones push**: Alertas automáticas
7. **Multi-tienda**: Soporte para múltiples sucursales