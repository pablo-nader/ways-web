# 02 — Routing y layout

## Dispatcher

[legacy/index.php](../legacy/index.php) es el único punto de entrada de
las páginas con UI. Su flujo es:

1. `session_start()`, fija zona horaria, `include 'conexion.php'`.
2. Si `$_SESSION['login']['status']` no es `'ready'` → redirige a `login.php`
   (o a `elegirLocal.php` si `'logged'`).
3. Inicializa el cliente por defecto (Consumidor Final, `id=1`) si no hay.
4. Procesa GET cortos (`?cargarDireccion`, `?cambiarUser`).
5. Incluye [legacy/body.php](../legacy/body.php), que arma la cabecera y
   menú lateral, y según `$_GET['menu']` y `$_GET['opc']` hace `include`
   del archivo del módulo.

## Mapa `?menu=&opc=` → archivo

| `menu`         | `opc`         | Archivo incluido                                                           | Propósito                                          |
| -------------- | ------------- | -------------------------------------------------------------------------- | -------------------------------------------------- |
| `facturacion`  | `ventas`      | [legacy/facturacion.php](../legacy/facturacion.php)                        | Carga de ticket, pago, finalización.               |
| `facturacion`  | `gastos`      | [legacy/facturacion.php](../legacy/facturacion.php)                        | Compras / gastos / retiros.                        |
| `facturacion`  | `caja`        | [legacy/facturacion.php](../legacy/facturacion.php)                        | Cierre diario (resumen tickets + retiros).         |
| `articulos`    | _(default)_   | [legacy/modulos/articulos/index.php](../legacy/modulos/articulos/index.php)| Home del módulo de artículos.                      |
| `articulos`    | `nuevo`       | [legacy/modulos/articulos/nuevo.php](../legacy/modulos/articulos/nuevo.php) | Alta rápida (barra + nombre).                     |
| `articulos`    | `editar`      | [legacy/modulos/articulos/editar.php](../legacy/modulos/articulos/editar.php) | Edición completa (precios, ofertas, FKs).        |
| `articulos`    | `ver-todos`   | [legacy/modulos/articulos/ver-todos.php](../legacy/modulos/articulos/ver-todos.php) | Listado filtrable por proveedor.            |
| `articulos`    | `grupos`      | [legacy/modulos/articulos/grupos.php](../legacy/modulos/articulos/grupos.php) | CRUD de grupos + reglas de oferta.               |
| `articulos`    | `marcas`      | [legacy/modulos/articulos/marcas.php](../legacy/modulos/articulos/marcas.php) | CRUD de marcas.                                  |
| `articulos`    | `proveedores` | [legacy/modulos/articulos/proveedores.php](../legacy/modulos/articulos/proveedores.php) | CRUD de proveedores.                       |
| `articulos`    | `stock`       | [legacy/modulos/articulos/stock.php](../legacy/modulos/articulos/stock.php) | Resúmenes y faltantes (con impresión).            |
| `usuarios`     | _(default)_   | [legacy/modulos/usuarios/index.php](../legacy/modulos/usuarios/index.php)   | Listado de usuarios.                              |
| `usuarios`     | `nuevo`       | [legacy/modulos/usuarios/nuevo.php](../legacy/modulos/usuarios/nuevo.php)   | Alta rápida de cliente.                           |
| `usuarios`     | `editar`      | [legacy/modulos/usuarios/editar.php](../legacy/modulos/usuarios/editar.php) | Edición completa (datos + acceso al sistema).     |
| `usuarios`     | `cc`          | [legacy/modulos/usuarios/cuenta-corriente.php](../legacy/modulos/usuarios/cuenta-corriente.php) | Estado de cuenta + pagos + ajustes.       |
| `estadisticas` | `cajaZ`       | [legacy/estadisticas.php](../legacy/estadisticas.php)                      | Cierre Z del día.                                  |
| `estadisticas` | `cajas`       | [legacy/estadisticas.php](../legacy/estadisticas.php)                      | Historial de cajas cerradas.                       |
| `actualizar`   | _(cualquiera)_| [legacy/actualizar.php](../legacy/actualizar.php)                          | Sincronización remota de artículos.                |
| `login`        | _(cualquiera)_| [legacy/login.php](../legacy/login.php)                                    | Pantalla de login.                                 |
| `logout`       | _(cualquiera)_| Destruye sesión y redirige.                                                | Logout.                                            |
| `elegirLocal`  | _(cualquiera)_| [legacy/elegirLocal.php](../legacy/elegirLocal.php)                        | Selector de punto de venta.                        |
| _(otro)_       | _(otro)_      | [legacy/default.php](../legacy/default.php)                                | Placeholder "Próximamente".                        |

### Parámetros GET especiales (atajos del dispatcher)

| Parámetro                | Efecto                                                                           |
| ------------------------ | -------------------------------------------------------------------------------- |
| `?cargarDireccion={dir}` | Setea `$_SESSION['direccion']` y vuelve a `facturacion&opc=ventas`.              |
| `?cambiarUser={id}`      | Cambia el cliente del ticket en curso.                                           |

## Layout ([legacy/body.php](../legacy/body.php))

- Navbar superior con marca **Ways**.
- Menú lateral colapsable (MetisMenu) con los 4 módulos:
  Facturación, Artículos, Usuarios, Estadísticas.
- Barra de **info del cliente** (solo durante ventas y solo si no es
  Consumidor Final): nombre, domicilio, teléfono, acuerdo, saldo.
- Footer con nombre del local + horario + zona horaria.
- Clase CSS `color_{id_punto_venta}` para diferenciar branding por sucursal.

## Páginas auxiliares (sin layout)

Endpoints AJAX y de impresión (ver detalle en
[09-endpoints-ajax.md](./09-endpoints-ajax.md) y
[08-tickets-impresion.md](./08-tickets-impresion.md)):

- `buscar.php`, `mostrarArticulos.php`, `mostrarClientes.php`,
  `mostrarClientesCC.php`, `filtrarArticulo.php`, `filtrarUsuario.php`,
  `combos.php`, `cargarCodigo.php`.
- `ticket.php`, `reTicket.php`, `reTicketOk.php`, `ticketOk.php`,
  `ticketCC.php`, `ticketRetiro.php`, `imprimirArticulos.php`.
- `404.php` y `errores/{403,404,405,500,503,offline,countdown}.php`.
