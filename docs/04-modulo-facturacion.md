# 04 — Módulo Facturación

Archivo único: [legacy/facturacion.php](../legacy/facturacion.php)
(>1500 líneas). Despacha tres sub-pantallas según `?opc=`:

- `ventas` — carga de ticket, pago, finalización (devoluciones inclusive).
- `gastos` — compras a proveedores, sueldos, viáticos, impuestos, retiros.
- `caja` — cierre diario del local.

## 04.1 Ventas (`?opc=ventas`)

### Estado en sesión

Mientras se arma el ticket, todo vive en `$_SESSION`:

```text
$_SESSION['ticket'][barcode] = {
   mostrarID, barra, cantidad, descripcion,
   precio, total, id_area, grupo
}
$_SESSION['ticket']['OF<barcode>'] = { ...línea de descuento por oferta... }
$_SESSION['ticket']['OF<id_grupo>'] = { ...línea de descuento por oferta de grupo... }
$_SESSION['total'], $_SESSION['descuento'], $_SESSION['vuelto']
$_SESSION['grupo'][id_grupo] = { cantidad, importe }
$_SESSION['cliente'] = { id, cliente, acuerdo, saldo, ... }
$_SESSION['direccion']  // delivery opcional
```

### GET / atajos

| Param                       | Acción                                                                 |
| --------------------------- | ---------------------------------------------------------------------- |
| `?guardar=actual`           | Guarda el ticket actual en `$_SESSION['guardado'][n]` (n=1..3).        |
| `?guardar=recuperar1\|2\|3` | Intercambia el slot guardado con el actual.                            |
| `?cambiarUser={id}`         | Cambia el cliente del ticket (busca en `usuarios`).                    |
| `?agregar={barcode}`        | Inserta un producto sin tipearlo (desde el modal de búsqueda).         |
| `?cargarDireccion={dir}`    | Setea domicilio de delivery.                                           |
| `?eliminar={ticket_id}`     | (En `caja`) elimina ticket → revierte stock + saldo.                   |
| `?restaurar={ticket_id}`    | (En `caja`) revierte la eliminación.                                   |
| `?retiroEfectivo={importe}` | (En `caja`) registra retiro: inserta gasto tipo=95 + abre `ticketRetiro.php`. |

### POST / acciones

| `accion`     | Efecto                                                              |
| ------------ | ------------------------------------------------------------------- |
| `Cargar`     | Suma un producto al ticket por código de barra y cantidad.          |
| `Eliminar`   | Quita una línea del ticket.                                         |
| `Siguiente`  | Pasa a la pantalla de pago (F9).                                    |
| `Finalizar`  | Confirma venta, persiste, abre impresión (F9 sobre la pantalla de pago). |
| `Descartar`  | Borra el ticket en curso (F10).                                     |

### Resolución de código de barra

```php
if (strlen($barcode) < 7) {
    SELECT ... FROM articulos WHERE ID = $barcode AND activo = 1
} else {
    SELECT ... FROM articulos
        JOIN codigos_barra ON ...
        WHERE codigos_barra.codigo = $barcode AND articulos.activo = 1
}
```

Códigos cortos = ID interno (ítems sin código de barras escaneable, p. ej.
verdulería). Códigos largos = barra real → tabla `codigos_barra`.

### Motor de ofertas

Al agregar un ítem, [legacy/funciones.php](../legacy/funciones.php) ejecuta:

1. `comprobarOfertaGrupo($id_grupo, ...)` sobre el agregado del grupo.
2. `comprobarOferta($barcode, ...)` sobre el artículo.

Tipos (mutuamente excluyentes por flag):

| Tipo                | Activación                                | Cálculo                                                              |
| ------------------- | ----------------------------------------- | -------------------------------------------------------------------- |
| `OfertaHora`        | `OfertaHora=1` y hora actual ∈ rango      | `(precio − precioOferta) * cantidad` (negativo, va al descuento).    |
| `OfertaDia`         | `OfertaDia=1` y fecha ∈ rango             | Igual que oferta hora.                                               |
| `OfertaCant`        | `OfertaCant=1` y `cantidad >= OfertaCantN`| `(precio − precioCant) * OfertaCantN * floor(cantidad / OfertaCantN)`. Redondea a `.00` o `.50`. |
| Oferta de grupo (cant.) | `grupos.ofertaCantidad=1` y total cant. ≥ umbral | Aplica precio de "bulto" sobre cada N ítems del grupo.       |
| Oferta de grupo (directa) | `grupos.ofertaDirecta=1`            | `importe * descuento%` negativo.                                     |

El descuento se persiste como una línea sintética con clave `OF<id>` en
`$_SESSION['ticket']` y suma a `$_SESSION['descuento']`.

### Pantalla de pago

Inputs: `efectivo`, `tarjetas`, `c_corriente`. Reglas de validación:

- Tolerancia: se acepta sobrepago hasta **+$10**
  (`$pagoTotal = efectivo + tarjetas + c_corriente + 10`).
- `total == 0` → transacción gratuita permitida.
- `total < 0` → es devolución; si cliente=1 (mostrador) se devuelve en
  efectivo; si no, se acredita en cuenta.
- `tarjetas > 0 && vuelto > 0` → ERROR (no se da vuelto sobre tarjeta).
- `c_corriente > 0 && vuelto > 0` → ERROR (no se da vuelto sobre cuenta).
- `vuelto > 20` → ERROR (vuelto mayor a $20 se considera sospechoso).
- Si `c_corriente > 0` y el cliente no es Consumidor Final:
  `saldo + c_corriente <= acuerdo` o ERROR.

### Persistencia de la venta

```sql
INSERT INTO ventas (
    fecha, articulos, subtotal, descuento, total,
    efectivo, tarjetas, c_corriente, vuelto, saldo,
    id_usuario, cliente, c1, c2, c3, c4, c5, c6,
    tipo,                  -- 1 = venta, 2 = devolución
    id_punto_venta
)
```

- `articulos` se **serializa a mano**: `barcode/qty/desc/price/total*` repetido
  con `*` como separador de líneas.
- Tras el insert: `existencia -= cantidad` por cada artículo.
- Si `c_corriente > 0`: `usuarios.saldo += c_corriente` para el cliente.
- Número de ticket = `sprintf('%04d-%08d', $id_punto_venta, $venta_id)`.
- Se abre [ticket.php](../legacy/ticket.php) en una ventana popup que se
  imprime sola, y luego [ticketOk.php](../legacy/ticketOk.php) limpia las
  claves de sesión del ticket.

### Atajos de teclado

Definidos en [legacy/index.php](../legacy/index.php) (JS, líneas ~71-185):

| Tecla       | Acción                                                        |
| ----------- | ------------------------------------------------------------- |
| `F9`        | Siguiente / Finalizar.                                        |
| `F10`       | Descartar (o guardar/recuperar según contexto).               |
| `F12`       | Abre modal genérico.                                          |
| `+` (107)   | Foco al campo cantidad.                                       |
| `−` (109)   | Foco al campo código de barra.                                |
| `!` `@` `#` `$` `%` `^` | Atajos a los códigos rápidos `711, 688, 1337, 710, 709, 697`. |

## 04.2 Gastos (`?opc=gastos`)

Form de carga de egresos. Campo `tipo` puede ser:

- ID de proveedor (FK a `proveedores`).
- `99` Otros (se completa `otrosDetalle`).
- `98` Sueldos.
- `97` Viáticos.
- `96` Impuestos.
- `95` Retiros (lo usa el flujo de retiro en `caja`).

`POST enviar=Ingresar Gasto`:

```sql
INSERT INTO gastos (
    nombre, fecha, tipo, otrosDetalle, importe,
    id_area, facturaNumero,
    id_usuario, id_punto_venta
)
```

## 04.3 Caja diaria (`?opc=caja`)

Resumen del local desde el último cierre:

```sql
SELECT tipo, COUNT(*) cantidad, MIN(fecha) primero, MAX(fecha) ultimo,
       SUM(efectivo - vuelto) efectivo,
       SUM(tarjetas), SUM(c_corriente), SUM(vuelto),
       SUM(total), SUM(saldo),
       SUM(c1), SUM(c2), SUM(c3), SUM(c4), SUM(c5), SUM(c6)
FROM ventas
WHERE id_punto_venta = :pv AND cerrada = 0 AND eliminado = 0 AND tipo IN (1,2,3)
GROUP BY tipo
```

Muestra:

- Tickets agrupados por categoría (c1..c8).
- Desglose por medio de pago.
- Caja disponible = efectivo − retiros.
- Gastos del período por tipo.

Acciones disponibles desde esta pantalla:

- **Eliminar ticket** (`?eliminar=`) → marca `eliminado=1`, restaura
  stock y descuenta saldo del cliente si lo había aumentado.
- **Restaurar ticket** (`?restaurar=`) → revierte la eliminación.
- **Retirar efectivo** (`?retiroEfectivo=`) → inserta `gastos` tipo=95
  e imprime [ticketRetiro.php](../legacy/ticketRetiro.php).
