# 03 — Autenticación y sesiones

## Login ([legacy/login.php](../legacy/login.php))

1. Form: usuario + contraseña + dropdown limitado a usuarios cuyo
   `tipoUser IN (2,3,4)` (excluye clientes).
2. `SELECT FROM usuarios WHERE user = ? AND activo = 1` (sin _prepared
   statement_).
3. **Comparación de contraseña en texto plano**:
   `if ($user['pass'] == $pass)`.
4. Resolución del local (`puntos_venta`) según
   `usuario_rol_puntoventa`:
   - **0 locales habilitados** → error: "el usuario no tiene locales".
   - **1 local** → se autoselecciona y `status = 'ready'`.
   - **2+ locales** → `status = 'logged'` y redirige a
     [elegirLocal.php](../legacy/elegirLocal.php).

## Selección de local ([legacy/elegirLocal.php](../legacy/elegirLocal.php))

- Se accede solo cuando `status = 'logged'`.
- Lista los puntos de venta del usuario; al seleccionar valida en
  `usuario_rol_puntoventa` que el usuario tenga acceso, setea
  `$_SESSION['login']['punto_venta']` (id, nombre, domicilio, horario)
  y deja `status = 'ready'`.

## Logout ([legacy/logout.php](../legacy/logout.php))

- `session_destroy()` y redirige a `login.php`.

## Claves de `$_SESSION`

| Clave                              | Contenido                                                                 |
| ---------------------------------- | ------------------------------------------------------------------------- |
| `login.status`                     | `null` \| `'logged'` \| `'ready'`                                         |
| `login.id`, `login.user`, `login.tipoUser` | Datos del usuario logueado.                                       |
| `login.punto_venta`                | Array `{id, nombre, domicilio, horario}` del local activo.                |
| `cliente`                          | Cliente actual de la venta (`{id, cliente, acuerdo, saldo, ...}`). Default: Consumidor Final (id=1). |
| `ticket`                           | Mapa `barcode → {mostrarID, barra, cantidad, descripcion, precio, total, id_area, grupo}`. Las claves `OF{barcode}` y `OF{grupo}` representan descuentos de oferta. |
| `total`, `descuento`, `vuelto`     | Totales y descuento acumulados del ticket en curso.                       |
| `grupo`                            | Acumulado por grupo `{cantidad, importe}` para evaluar ofertas grupales.  |
| `guardado[1..3]`                   | Hasta 3 tickets guardados en pausa (atajo F10).                           |
| `direccion`                        | Domicilio de envío / delivery del ticket actual.                          |
| `t_numero`, `t_fecha`, `tipo`      | Metadatos del ticket recién finalizado (para impresión).                  |

## Modelo de roles (definido en v2.0, **no enforzado**)

- Catálogo en `roles`: `Administrador`, `Encargado`, `Vendedor`.
- Asignación en `usuario_rol_puntoventa` (m:n entre `usuarios`, `roles`,
  `puntos_venta`) → un usuario puede tener distinto rol según el local.
- **El código no chequea el rol** antes de servir cada acción: cualquier
  usuario logueado puede acceder a cualquier `?menu=`. Es deuda pendiente
  prioritaria.

## Cliente "Consumidor Final"

- ID hardcodeado **`1`** en [legacy/index.php](../legacy/index.php#L12-L19).
- Se setea automáticamente como cliente del ticket cuando se inicia sesión
  o cuando no hay otro cliente seleccionado.
- Los flujos de cuenta corriente comparan contra `id != 1` para distinguir
  ventas al mostrador vs. ventas a clientes con cuenta.

## Riesgos de auth (ver [12-riesgos.md](./12-riesgos.md))

- Contraseñas en texto plano.
- SQL injection en el login.
- Sin `session_regenerate_id()` después de login.
- Sin rate limiting / bloqueo por intentos fallidos.
- Sin CSRF tokens.
- Sin chequeo real de rol — cualquier usuario válido puede operar
  cualquier módulo.
