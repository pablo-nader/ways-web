# 09 — Endpoints AJAX

Páginas sin layout que devuelven HTML / texto plano y son consumidas
desde el JavaScript de [legacy/index.php](../legacy/index.php).

## [legacy/buscar.php](../legacy/buscar.php)

- **POST**: `valorBusqueda` (código de barra o ID corto).
- **Lógica**:
  ```php
  if (strlen($valor) < 7) {
      // Tratar como ID interno
      SELECT nombre, id_area, precio FROM articulos WHERE ID = ? AND activo = 1
  } else {
      SELECT ... FROM articulos JOIN codigos_barra
          WHERE codigos_barra.codigo = ? AND articulos.activo = 1
  }
  ```
- **Output**: texto `nombre,precio` (lo parsea el front para autocompletar
  los inputs de la pantalla de venta).

## [legacy/mostrarArticulos.php](../legacy/mostrarArticulos.php)

- **POST**: `valorBusqueda` (texto libre).
- **Query**: `SELECT FROM articulos WHERE nombre LIKE %?% OR ... ORDER BY
  nombre LIMIT 100`.
- **Output**: tabla HTML (ID, nombre, precio venta, precio oferta, precio
  por cantidad, botón "Agregar" → vuelve a `index.php?agregar=<barcode>`).

## [legacy/mostrarClientes.php](../legacy/mostrarClientes.php)

- **POST**: `valorBusqueda`.
- **Query**: `SELECT FROM usuarios WHERE user LIKE %?% OR nombre OR
  apellido OR tel OR id OR cel LIMIT 20`.
- **Output**: tabla con (ID, nombre, domicilio, tel, cel, saldo, acuerdo,
  botón "Seleccionar" → `?cambiarUser=<id>`).

## [legacy/mostrarClientesCC.php](../legacy/mostrarClientesCC.php)

- Igual a `mostrarClientes.php` pero pensado para el módulo de cuenta
  corriente: el botón redirige a `?menu=usuarios&opc=cc&usuario=<id>`.

## [legacy/filtrarArticulo.php](../legacy/filtrarArticulo.php)

- **POST**: combinación de filtros (proveedor, nombre, código, grupo, marca).
- **Output**: tabla HTML para los listados administrativos del módulo
  artículos. Incluye un intento parcial de saneo de input (reemplazo de
  caracteres) pero no es una protección efectiva contra SQL injection.

## [legacy/filtrarUsuario.php](../legacy/filtrarUsuario.php)

- Equivalente a `filtrarArticulo.php` pero para usuarios.

## [legacy/combos.php](../legacy/combos.php)

- Buscador de artículos para armar **combos** / vincular ítems a
  promociones. Mismo patrón: `valorBusqueda` + tabla HTML.

## [legacy/cargarCodigo.php](../legacy/cargarCodigo.php)

Ya descrito en [05-modulo-articulos.md](./05-modulo-articulos.md#0510-códigos-de-barra--endpoint-ajax).
Es el único endpoint AJAX que valida unicidad y devuelve "EXITO/ERROR" en
texto plano.
