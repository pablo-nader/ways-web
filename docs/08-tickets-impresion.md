# 08 — Tickets e impresión

Todos los archivos de impresión son páginas de 300 px de ancho diseñadas
para impresoras térmicas, sin layout (sin `body.php`). Todas hacen
`window.print()` automáticamente al perder foco / al cargar.

## 08.1 [legacy/ticket.php](../legacy/ticket.php) — Ticket de venta original

- **Input**: `$_SESSION['ticket']`, `$_SESSION['total']`,
  `$_SESSION['descuento']`, `$_SESSION['vuelto']`,
  `$_SESSION['login']['punto_venta']`, `$_SESSION['cliente']`,
  `$_SESSION['t_numero']`, `$_SESSION['t_fecha']`.
- **Header**: "ORIGINAL" o "DUPLICADO" (en reimpresiones).
- Fecha/hora + número de ticket (`{punto_venta(4)}-{id(8)}`).
- Datos del local (nombre, domicilio, horario).
- **Domicilio de delivery** si `$_SESSION['direccion']` está seteado.
- **Datos del cliente** si no es Consumidor Final: nombre, domicilio,
  saldo nuevo (acumulado).
- Tabla de items (4 columnas: Cant × Precio = Total / Descripción).
- Subtotal, descuento, total.
- **Sección COMANDA**: si hay items con `id_area = 8`, se imprime aparte
  para cocina con líneas extendidas para anotar.
- Footer: redes sociales (Instagram `waysmdq`, Facebook, WhatsApp
  `223 6969031` — todos hardcodeados).
- Tras imprimir, [legacy/ticketOk.php](../legacy/ticketOk.php) limpia las
  claves de sesión del ticket.

## 08.2 [legacy/reTicket.php](../legacy/reTicket.php) — Reimpresión

- **Input**: `?id={ticket_id}`.
- Query: `SELECT FROM ventas WHERE id_punto_venta = :pv AND id = :id`.
- Parsea el campo `articulos` (formato custom `barcode/qty/desc/price/total*`).
- Líneas con `barcode < 10000` → formato venta normal.
- Líneas con `barcode >= 10000` → formato invertido (otros conceptos).
- Líneas que empiezan con `OF` → renglones de descuento (negativos).
- Header marcado como "DUPLICADO".
- Confirmación en [legacy/reTicketOk.php](../legacy/reTicketOk.php).

## 08.3 [legacy/ticketCC.php](../legacy/ticketCC.php) — Cierre de caja

- **Input**: `?id={cierre_id}` de la tabla `cajas`.
- Secciones:
  - **Ventas por categoría** (c1..c8): Almacén, Verdulería, Fiambrería,
    Cigarrillos, Carga Virtual, SUBE, Sorteo…
  - **Compras por categoría** (g_c1..g_c8): mismas categorías para gastos.
  - **Resumen de caja**: efectivo, tarjetas, cuenta corriente, saldo,
    retiros.
  - **Diferencia de caja**: `(efectivo − retiros) * −1`.

## 08.4 [legacy/ticketRetiro.php](../legacy/ticketRetiro.php) — Retiro de efectivo

- **Input**: `?id={gasto_id}` (de `gastos` con `tipo=95`).
- Muestra usuario, importe retirado y línea para firma.

## 08.5 [legacy/imprimirArticulos.php](../legacy/imprimirArticulos.php) — Listado para reposición

- **Input**: `?id={proveedor_id}&tipo={1|2}`.
  - `tipo=1`: artículos con `existencia <= 0` (faltantes).
  - `tipo=2`: artículos con `existencia < existenciaMinima AND > 0`
    (bajo mínimo).
- Output: lista simple (300 px), nombre del proveedor, título y cuerpo.
