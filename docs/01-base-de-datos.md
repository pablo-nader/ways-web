# 01 — Esquema de base de datos

> Las tablas se infieren del código y de los scripts SQL versionados en
> [legacy/sql/](../legacy/sql/). El esquema base preexistía a este repo;
> solo se versionaron los _deltas_ 1.0 y 2.0.

## Tablas y rol funcional

| Tabla                       | Rol                                                                                              |
| --------------------------- | ------------------------------------------------------------------------------------------------ |
| `usuarios`                  | Personas: clientes, vendedores, administradores. Incluye `acuerdo` y `saldo` para cuenta corriente. |
| `roles`                     | Catálogo de roles (Administrador, Encargado, Vendedor) — agregado en v2.0.                       |
| `usuario_rol_puntoventa`    | Permite asignar a un usuario distinto rol según el local. Definido pero **no enforzado** en código. |
| `puntos_venta`              | Sucursales (nombre, domicilio, horario, facebook).                                               |
| `articulos`                 | Catálogo de productos. Conserva `barra` legacy + relaciones con `codigos_barra`.                 |
| `codigos_barra`             | N códigos de barra por artículo (agregado en v1.0).                                              |
| `areas` (antes `caja`)      | Categorías/departamentos: Almacén, Verdulería, Fiambrería, Cigarrillos, Carga Virtual, SUBE, Sorteo… |
| `marcas`                    | Marcas, vinculadas a un proveedor y un grupo.                                                    |
| `grupos`                    | Grupos de producto con margen y reglas de oferta a nivel grupo.                                  |
| `proveedores`               | Proveedores.                                                                                     |
| `ventas`                    | Cualquier movimiento "comercial": venta, devolución, pago a cuenta, reprecio, ajuste.            |
| `gastos`                    | Egresos: compras a proveedores, sueldos, viáticos, impuestos, retiros de caja.                   |
| `cajas`                     | Cierre diario por punto de venta.                                                                |
| `cajav`                     | Cierre "virtual" (variante intermedia).                                                          |
| `cajaz`                     | Cierre Z auditable (concepto, ingreso, egreso, final).                                           |

## Columnas relevantes (resumen)

### `usuarios`

| Columna        | Tipo / nota                                                  |
| -------------- | ------------------------------------------------------------ |
| `id`           | PK.                                                          |
| `tipoUser`     | 1=Cliente, 2=Vendedor, 3=Administrador, 4=Super Admin.       |
| `user`, `pass` | Usuario (suele ser `nombre apellido`) y contraseña en **texto plano**. |
| `nombre`, `apellido`, `dni`, `nacimiento`, `domicilio`, `tel`, `cel`, `mail` | Datos personales. |
| `acuerdo`      | Límite de crédito (cuenta corriente).                        |
| `saldo`        | Saldo actual de cuenta corriente.                            |
| `lista`        | 1=Normal, 2=Especial, 3=−5 %, 4=−10 % (lista de precios aplicada). |
| `activo`       | Soft delete.                                                 |

### `articulos`

| Columna                        | Notas                                          |
| ------------------------------ | ---------------------------------------------- |
| `ID`                           | PK numérica corta (los IDs <7 dígitos se usan como entrada rápida). |
| `barra`                        | Código de barra legacy.                         |
| `codigo`                       | Código interno alterno.                         |
| `nombre`, `nombreOferta`       | Nombre normal / nombre cuando hay oferta.       |
| `lista`, `dtoGral`             | Precio de lista (costo) y descuento general.    |
| `costo`, `costoOferta`         | Costo nominal y costo en oferta.                |
| `precio`, `precioOferta`, `precioCant`, `precioEmp` | Precios: normal, oferta, por cantidad, empleado. |
| `existencia`, `existenciaMinima`, `reposicion`, `uBulto`, `tolerancia` | Stock y reposición. |
| `producto`, `activo`           | Flags (es producto vs. servicio; soft delete).  |
| `OfertaDia`, `OfertaDiaDesde`, `OfertaDiaHasta` | Oferta por rango de fechas.    |
| `OfertaHora`, `OfertaHoraDesde`, `OfertaHoraHasta` | Oferta por rango horario.    |
| `OfertaCant`, `OfertaCantN`    | Oferta por cantidad mínima.                     |
| `id_area`, `id_proveedor`, `id_marca`, `id_grupo` | FKs (renombradas en v2.0). |

### `codigos_barra`

| Columna       | Notas                                          |
| ------------- | ---------------------------------------------- |
| `id`          | PK.                                            |
| `codigo`      | UNIQUE; código escaneado.                      |
| `id_articulo` | FK → `articulos.ID`.                           |
| `fecha_creacion`, `fecha_edicion`, `fecha_eliminacion` | Auditoría.            |

### `grupos`

| Columna                                                  | Notas                                |
| -------------------------------------------------------- | ------------------------------------ |
| `id`, `nombre`, `descripcion`                            |                                      |
| `margen`                                                 | Margen de utilidad sugerido.         |
| `ofertaCantidad`, `cantidad`, `precio`                   | Oferta por cantidad agregada del grupo. |
| `ofertaDirecta`, `descuento`                             | Descuento porcentual directo.        |
| `horas`, `hDesde`, `hHasta`, `dias`, `dDesde`, `dHasta`  | Restricciones temporales.            |

### `marcas`

`id`, `nombre`, `proveedor` (FK → `proveedores`), `grupo` (FK → `grupos`).

### `ventas`

| Columna                              | Notas                                          |
| ------------------------------------ | ---------------------------------------------- |
| `id`                                 | PK; usado para construir el número de ticket.  |
| `fecha`                              | Timestamp.                                     |
| `articulos`                          | **Texto serializado a mano**: `barcode/qty/desc/price/total*` repetido. |
| `subtotal`, `descuento`, `total`     | Importes.                                      |
| `efectivo`, `tarjetas`, `c_corriente`, `vuelto`, `saldo` | Medios de pago.            |
| `id_usuario`                         | Vendedor que registró (FK → `usuarios`).        |
| `cliente`                            | FK → `usuarios.id` del cliente.                 |
| `c1` … `c6`                          | Totales por área (1..6).                        |
| `tipo`                               | 1=venta, 2=devolución, 3=pago a cuenta, 4=actualización/reprecio, 5=ajuste manual. |
| `actualizada`, `cerrada`, `eliminado`| Flags.                                          |
| `obs`                                | Observación libre.                              |
| `id_punto_venta`, `id_caja`          | FKs agregadas en v2.0.                          |

### `gastos`

| Columna                              | Notas                                          |
| ------------------------------------ | ---------------------------------------------- |
| `id`, `nombre`, `fecha`, `importe`   |                                                |
| `tipo`                               | ID de proveedor _o_ código especial: 99 Otros, 98 Sueldos, 97 Viáticos, 96 Impuestos, 95 Retiros. |
| `otrosDetalle`                       | Texto libre cuando `tipo=99`.                  |
| `id_area`                            | FK → `areas` (antes `caja`).                   |
| `facturaNumero`                      | Número de factura/comprobante.                 |
| `id_usuario`                         | Operador.                                      |
| `id_punto_venta`, `id_caja`          | FKs agregadas en v2.0.                         |
| `cerrada`                            | Flag de cierre.                                |

### `cajas` / `cajav` / `cajaz`

- `cajas`: cierre diario por punto de venta. Incluye totales por área
  (`c1`..`c8`), totales de gastos (`g_c1`..`g_c8`), `efectivo`,
  `tarjetas`, `c_corriente`, `saldo`, `retiros`, `cantidad` (tickets),
  `primero`/`ultimo` (id mínimo y máximo del día), `id_usuario`,
  `id_punto_venta`.
- `cajav`: variante intermedia (mismo patrón de columnas).
- `cajaz`: cierre Z auditable: `concepto`, `inicio`, `ingreso`, `egreso`,
  `final`, `tipo`, `id_usuario`, `id_punto_venta`.

## Evolución del esquema

### v1.0 — [legacy/sql/1.0.sql](../legacy/sql/1.0.sql)

- Crea la tabla `codigos_barra` (PK + `codigo` único + FK a
  `articulos.ID` + columnas de auditoría).
- **Migra** los `barra` existentes de `articulos` a `codigos_barra` para
  mantener compatibilidad.

### v2.0 — [legacy/sql/2.0.sql](../legacy/sql/2.0.sql) (~600 líneas de DDL)

Tres ejes:

1. **Multi-rol / multi-local (RBAC)**:
   - Crea `roles` y la pueblan con _Administrador, Encargado, Vendedor_.
   - Crea `usuario_rol_puntoventa` (m:n entre `usuarios`, `roles`,
     `puntos_venta`).
2. **Renombre por normalización** (FKs explícitas):
   - `caja` (tabla) → `areas`.
   - `articulos.caja` → `id_area`; `proveedor` → `id_proveedor`;
     `marca` → `id_marca`; `grupo` → `id_grupo`.
   - `gastos.caja` → `id_area`; `vendedor` → `id_usuario`;
     `idCaja` → `id_caja`.
   - `ventas.vendedor` → `id_usuario`; `idCaja` → `id_caja`.
   - `cajas.operador` / `cajav.operador` / `cajaz.operador` → `id_usuario`.
3. **Multi-local en transaccionales**:
   - Agrega `id_punto_venta` (con FK ON DELETE RESTRICT) a `ventas`,
     `cajas`, `cajav`, `cajaz`, `gastos`.

> No hay otros scripts: cualquier cambio posterior se aplicó manualmente
> en producción y no está versionado.
