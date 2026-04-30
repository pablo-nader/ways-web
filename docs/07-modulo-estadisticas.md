# 07 — Módulo Estadísticas

Archivo único: [legacy/estadisticas.php](../legacy/estadisticas.php).
Despacha por `?opc=`:

| `opc`     | Vista                                                       |
| --------- | ----------------------------------------------------------- |
| `cajaZ`   | Cierre Z del día (auditoría: inicio, ingresos, egresos, final). |
| `cajas`   | Historial de cajas cerradas (`cajas` + `cajav`).            |
| _(otro)_  | Home del módulo.                                            |

## Flujo del cierre de caja (visión global)

1. Durante el día las ventas viven en `ventas` con `cerrada = 0`.
2. Al cerrar caja desde `facturacion?opc=caja`, los totales agregados se
   guardan en `cajas` (incluye `c1..c8` por área, `g_c1..g_c8` por gasto
   por área, totales de medio de pago, retiros).
3. `cajaz` lleva un libro de movimientos auditables del día (apertura,
   ingresos por venta, egresos por gasto, cierre final) por punto de venta.
4. `estadisticas?opc=cajas` lista los cierres históricos y permite
   reimprimirlos vía [ticketCC.php](../legacy/ticketCC.php).
5. `estadisticas?opc=cajaZ` muestra el extracto Z del día.

## Datos mostrados

- Por categoría (c1..c8): Almacén, Verdulería, Fiambrería, Cigarrillos,
  Carga Virtual, SUBE, Sorteo, etc.
- Por medio de pago: efectivo, tarjetas, cuenta corriente.
- Diferencia de caja: `(efectivo − retiros) * −1` (si negativo, faltó;
  si positivo, sobró).
- Filtros por punto de venta (siempre se respeta el local activo).
