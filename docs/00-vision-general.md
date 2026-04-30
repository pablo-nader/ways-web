# 00 — Visión general

## ¿Qué es WAYS?

Sistema de **punto de venta y gestión comercial** para autoservicio /
almacén / kiosko en Argentina. Cubre:

- Ventas y devoluciones (con impresión de ticket).
- Gestión de stock y artículos (con códigos de barra múltiples).
- Cuenta corriente de clientes (acuerdo, saldo, ajustes, repricing).
- Compras / gastos a proveedores.
- Cierre de caja diario (con totales por área y por medio de pago).
- Estadísticas: cajas Z, historial.
- Multi-local (varios puntos de venta sobre la misma base).
- Sincronización de artículos contra un servidor central.

## Stack

| Capa            | Tecnología actual                                 |
| --------------- | ------------------------------------------------- |
| Lenguaje        | PHP 7+ procedural (sin Composer, sin autoload)    |
| BD              | MySQL accedido vía `mysqli` (sin sentencias preparadas en general) |
| Sesiones        | `$_SESSION` nativo de PHP                         |
| UI              | Bootstrap 5.2.0-beta1 (CDN), jQuery 3.6.0 (CDN)   |
| Iconografía     | Font Awesome 6 (en `assets/lib/font-awesome/`)    |
| Menú lateral    | MetisMenu (en `assets/lib/metismenu/`)            |
| Estilos propios | `assets/css/main.css`, `theme.css`, `ticket.css`, `ways.css` |
| Zona horaria    | `America/Argentina/Buenos_Aires` (fijada en [legacy/index.php](../legacy/index.php)) |
| Moneda          | ARS (`$`)                                         |

No hay framework PHP: el dispatcher es un simple `switch` por query string
en [legacy/index.php](../legacy/index.php).

## Arquitectura de alto nivel

```
                   Navegador (Bootstrap + jQuery)
                              │
                              ▼
   index.php (dispatcher: ?menu=...&opc=...)
                              │
        ┌─────────────┬───────┴────────┬──────────────┐
        ▼             ▼                ▼              ▼
 facturacion.php  modulos/...   estadisticas.php   actualizar.php
 (ventas/gastos)  (CRUDs)       (cierres)          (sync remota)
        │             │                │              │
        └─────────────┴────────┬───────┴──────────────┘
                               ▼
                       conexion.php (mysqli)
                               ▼
                            MySQL
```

- **Toda página** incluye `conexion.php`, abre sesión y reenvía a `body.php`
  para layout. `body.php` decide qué archivo `include`-ar según `?menu`.
- Las acciones AJAX (búsquedas en vivo, alta de códigos de barra) se
  manejan con archivos `mostrar*.php` / `filtrar*.php` / `buscar.php` /
  `cargarCodigo.php` que devuelven HTML o texto plano.
- El **estado del ticket en curso** vive en `$_SESSION` hasta que se
  finaliza la venta; recién ahí se inserta en `ventas`.

## Conceptos del dominio

| Concepto              | Tabla / clave                | Notas                                                        |
| --------------------- | ---------------------------- | ------------------------------------------------------------ |
| **Punto de venta**    | `puntos_venta`               | Sucursal/local. Cada usuario puede tener acceso a varios.    |
| **Rol**               | `roles` + `usuario_rol_puntoventa` | Administrador, Encargado, Vendedor (definido en v2.0).  |
| **Usuario / cliente** | `usuarios.tipoUser`          | 1=Cliente, 2=Vendedor, 3=Administrador, 4=Super Admin.       |
| **Consumidor Final**  | `usuarios.id = 1`            | Cliente por defecto cuando no se selecciona uno específico.  |
| **Artículo**          | `articulos`                  | `barra` legacy + N códigos en `codigos_barra`.               |
| **Área / categoría**  | `areas` (antes `caja`)       | Almacén, Verdulería, Fiambrería, Cigarrillos, etc. (8 cat.). |
| **Marca / Grupo / Proveedor** | `marcas`, `grupos`, `proveedores` | Clasificación y reglas de oferta a nivel grupo.   |
| **Oferta**            | flags en `articulos` y `grupos` | Por hora, por fecha, por cantidad, o por grupo.           |
| **Venta**             | `ventas.tipo = 1`            | Incluye items serializados, totales por área, vuelto, etc.   |
| **Devolución**        | `ventas.tipo = 2`            | Total negativo, revierte stock y saldo.                      |
| **Pago a cuenta**     | `ventas.tipo = 3`            | Sin items, ajusta saldo del cliente.                         |
| **Reprecio**          | `ventas.tipo = 4`            | Recalcula ventas no pagadas con la lista actual del cliente. |
| **Ajuste manual**     | `ventas.tipo = 5`            | Modificación libre del saldo con detalle.                    |
| **Cuenta corriente**  | `usuarios.acuerdo` + `usuarios.saldo` | `acuerdo` = límite de crédito; `saldo` = consumo actual. |
| **Caja**              | `cajas`, `cajav`, `cajaz`    | Cierre diario, virtual y Z (auditoría).                      |
| **Comanda**           | items con `id_area = 8`      | Se imprimen en sección aparte del ticket (cocina).           |

## Operativa típica de una venta

1. Vendedor inicia sesión y elige local (si tiene varios).
2. Por defecto el cliente es _Consumidor Final_; puede cambiarlo (modal
   de búsqueda → `mostrarClientes.php`).
3. Escanea o tipea código de barra → [legacy/buscar.php](../legacy/buscar.php)
   resuelve nombre y precio.
4. Se agrega al ticket (en `$_SESSION['ticket']`); se ejecutan las
   funciones de oferta (`comprobarOferta`, `comprobarOfertaGrupo`).
5. **F9** → pasa a la pantalla de pago (efectivo / tarjetas / cuenta
   corriente). **F10** → descarta o guarda el ticket.
6. Al confirmar: se descuenta stock, se actualiza saldo del cliente si
   pagó con cuenta corriente, se inserta en `ventas`, se genera número
   de ticket `{punto_venta(4)}-{id(8)}` y se abre `ticket.php` para
   imprimir.
