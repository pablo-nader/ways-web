# 05 — Módulo Artículos

Vive en [legacy/modulos/articulos/](../legacy/modulos/articulos/).
Cubre alta, edición, listados, stock, marcas, grupos, proveedores y
gestión de códigos de barra.

## 05.1 Home — `index.php`

Punto de entrada del módulo. Muestra accesos a las sub-secciones (Nuevo,
Ver Todos, Stock, Marcas, Grupos, Proveedores).

## 05.2 Alta rápida — `nuevo.php`

- Inputs: `barra` (numérico) y `nombre`.
- Lógica:
  1. Busca el barcode en `articulos JOIN codigos_barra`.
  2. Si **ya existe** y es del mismo artículo → redirige a edición.
  3. Si **existe en otro artículo** → redirige igual a edición (con conflicto).
  4. Si no existe → `INSERT INTO articulos (barra, nombre)` y redirige a
     `editar?id=<nuevo_id>`.

## 05.3 Edición completa — `editar.php`

Pantalla principal del CRUD de artículos. Carga el artículo por
`?id=` y permite editar todo:

| Sección                     | Campos                                                                 |
| --------------------------- | ---------------------------------------------------------------------- |
| Identificación              | `codigo`, `nombre`, `nombreOferta`.                                    |
| Costos                      | `lista`, `dtoGral`, `costo`, `costoOferta`.                            |
| Precios                     | `precio`, `precioOferta`, `precioCant`, `precioEmp`.                   |
| Stock                       | `existencia`, `existenciaMinima`, `reposicion`, `uBulto`, `tolerancia`. |
| Clasificación (FKs)         | `id_area`, `id_proveedor`, `id_marca`, `id_grupo`.                     |
| Flags                       | `activo` (soft delete), `producto` (es producto vs servicio).          |
| Oferta por fecha            | `OfertaDia`, `OfertaDiaDesde`, `OfertaDiaHasta`.                       |
| Oferta por hora             | `OfertaHora`, `OfertaHoraDesde`, `OfertaHoraHasta`.                    |
| Oferta por cantidad         | `OfertaCant`, `OfertaCantN`.                                            |
| Códigos de barra            | Lista los `codigos_barra` del artículo + modal para agregar uno nuevo (POST a [cargarCodigo.php](../legacy/cargarCodigo.php)). |

## 05.4 Listado — `ver-todos.php`

- Filtro por proveedor (dropdown).
- Tabla: ID, nombre, unidades por bulto, costos (con/sin IVA dividiendo
  por 1,21), precio de venta, acciones.
- Acciones: editar, eliminar (soft `activo=0`), restaurar (`activo=1`).

## 05.5 Stock — `stock.php`

Reportes de inventario:

- **Resumen total**: unidades totales y valuación a múltiples precios
  (lista, costo, venta, oferta, bulto):
  ```sql
  SELECT SUM(existencia), SUM(precio*existencia), SUM(precioOferta*existencia), ...
  FROM articulos WHERE producto=1 AND activo=1
  ```
- **Sin stock**: artículos con `existencia <= 0`, filtrable por proveedor.
  Botón "Imprimir" → [imprimirArticulos.php](../legacy/imprimirArticulos.php)
  con `tipo=1`.
- **Bajo mínimo**: `existencia < existenciaMinima AND existencia > 0`.
  Idem impresión con `tipo=2`.

## 05.6 Marcas — `marcas.php`

CRUD simple de `marcas`. Campos: `nombre`, `proveedor` (FK), `grupo` (FK).

## 05.7 Grupos — `grupos.php`

CRUD de `grupos` con configuración de **ofertas a nivel grupo**:

- `nombre`, `descripcion`, `margen`.
- Oferta por cantidad: `ofertaCantidad`, `cantidad`, `precio`.
- Oferta directa porcentual: `ofertaDirecta`, `descuento`.
- Restricciones temporales: `horas` + `hDesde`/`hHasta`,
  `dias` + `dDesde`/`dHasta`.

## 05.8 Proveedores — `proveedores.php`

CRUD básico de `proveedores`.

## 05.9 Cambiar código — `cambiarCodigo.php`

Renombra/sustituye el código interno de un artículo (operación poco
frecuente pero soportada).

## 05.10 Códigos de barra — endpoint AJAX

[legacy/cargarCodigo.php](../legacy/cargarCodigo.php) (POST):

| Input        | Validación                                                  |
| ------------ | ----------------------------------------------------------- |
| `id`         | ID de artículo destino.                                     |
| `barcode`    | No debe existir; si existe en _este_ artículo → "ya registrado"; si existe en otro → "registrado en otro artículo". |

Inserta en `codigos_barra (codigo, id_articulo)` y responde con un texto
plano `EXITO: ...` / `ERROR: ...` que el front muestra en el modal.
