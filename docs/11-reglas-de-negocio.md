# 11 — Reglas de negocio

Recopilación de las reglas implementadas en código, agrupadas por dominio.
Sirven como _backlog funcional_ para una eventual reescritura.

## 11.1 Ofertas / promociones

Las ofertas pueden ser **por artículo** (flags en `articulos`) o **por
grupo** (flags en `grupos`). Sólo se aplica una a la vez por ítem.

### Por artículo

| Tipo                    | Activación                                                  | Cálculo del descuento                                                            |
| ----------------------- | ----------------------------------------------------------- | -------------------------------------------------------------------------------- |
| Por hora (`OfertaHora`) | Hora actual ∈ `[OfertaHoraDesde, OfertaHoraHasta]`.         | `(precio − precioOferta) * cantidad` (negativo).                                 |
| Por fecha (`OfertaDia`) | Fecha actual ∈ `[OfertaDiaDesde, OfertaDiaHasta]`.          | Igual que oferta hora.                                                           |
| Por cantidad (`OfertaCant`) | `cantidad >= OfertaCantN`.                              | `(precio − precioCant) * OfertaCantN * floor(cantidad / OfertaCantN)`. Redondea a `.00` o `.50` más cercano. |

### Por grupo

| Tipo               | Activación                          | Cálculo                                               |
| ------------------ | ----------------------------------- | ----------------------------------------------------- |
| `ofertaCantidad`   | Suma de unidades del grupo ≥ `cantidad`. | Aplica `precio` (precio de bulto) cada N ítems.   |
| `ofertaDirecta`    | Siempre que el grupo esté en el ticket. | `importe * descuento%` (negativo).                |

Restricciones temporales del grupo: `horas` (`hDesde`/`hHasta`) y `dias`
(`dDesde`/`dHasta`).

## 11.2 Listas de precios

`usuarios.lista` aplica al cliente:

- 1 — Normal.
- 2 — Especial.
- 3 — −5 %.
- 4 — −10 %.

El **reprecio** de cuenta corriente recalcula las ventas no pagadas con
la `lista` actual del cliente y registra la diferencia como `ventas`
`tipo=4`.

## 11.3 Stock

- `existencia` se descuenta **al finalizar la venta**, no al agregar al
  ticket.
- Al eliminar/restaurar un ticket desde la pantalla de caja, el stock se
  revierte/aplica acorde.
- `existenciaMinima` y `reposicion` alimentan los listados de
  reposición ([imprimirArticulos.php](../legacy/imprimirArticulos.php)).
- `producto = 0` indica servicios o ítems no contables (no entran en los
  resúmenes de stock).

## 11.4 Cuenta corriente

- Cliente "Consumidor Final" (`id = 1`) **no** tiene cuenta corriente.
- Para el resto: cualquier movimiento que aumente saldo se valida
  `saldo + nuevo > acuerdo` y se aborta si lo supera.
- Los pagos (tipo=3) y los ajustes (tipo=5) modifican `saldo`
  directamente.
- El reprecio (tipo=4) genera un movimiento por la diferencia.

## 11.5 Pago / vuelto

- Tolerancia de sobrepago: hasta **+$10**.
- **No se da vuelto** sobre pagos con tarjeta ni sobre cuenta corriente.
- Vuelto > $20 se bloquea como sospechoso.
- `total < 0` (devolución):
  - Si cliente = Consumidor Final → vuelto en efectivo.
  - Si cliente con cuenta → se acredita en cuenta.

## 11.6 Áreas y comanda

- `id_area = 8` se imprime en una sección **COMANDA** separada del ticket
  (uso típico: cocina / preparación).
- Las áreas 1..6 contribuyen a `ventas.c1..c6` (totalizadores por
  categoría usados en cierre de caja).
- Áreas 7 y 8 también aparecen en los cierres `cajas.c7`/`c8`.

## 11.7 Multi-local

- `id_punto_venta` viaja en `ventas`, `gastos`, `cajas`, `cajav`, `cajaz`.
- Todas las consultas de operación filtran por el local activo en sesión.
- Un usuario puede operar varios locales (`usuario_rol_puntoventa`).

## 11.8 Atajos de teclado

(Detallados en [04-modulo-facturacion.md](./04-modulo-facturacion.md#atajos-de-teclado))

- F9 = Siguiente / Finalizar.
- F10 = Descartar / Guardar / Recuperar.
- F12 = Modal genérico.
- `+`/`−` = Foco en cantidad / código de barra.
- `! @ # $ % ^` = Códigos rápidos `711 / 688 / 1337 / 710 / 709 / 697`.

## 11.9 Tipos de movimiento (`ventas.tipo`)

| Valor | Descripción            |
| ----- | ---------------------- |
| 1     | Venta.                 |
| 2     | Devolución.            |
| 3     | Pago a cuenta.         |
| 4     | Reprecio (ajuste por cambio de lista). |
| 5     | Ajuste manual con detalle. |

## 11.10 Tipos de gasto (`gastos.tipo`)

| Valor    | Descripción                                            |
| -------- | ------------------------------------------------------ |
| ID > 0   | Pago a proveedor (FK implícita).                       |
| 95       | Retiro de caja.                                        |
| 96       | Impuestos.                                             |
| 97       | Viáticos.                                              |
| 98       | Sueldos.                                               |
| 99       | Otros (con `otrosDetalle`).                            |
