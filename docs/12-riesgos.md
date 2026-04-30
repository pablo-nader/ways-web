# 12 — Riesgos y deuda técnica

Lista priorizada de problemas detectados durante el análisis. Esto es lo
que cualquier auditoría externa marcaría primero.

## Crítico (atacar antes de cualquier ampliación)

1. **SQL Injection en todo el código**.
   Concatenación directa de variables `$_GET` / `$_POST` / `$_SESSION` en
   las consultas. No hay `mysqli_prepare` ni PDO. Ejemplos representativos:
   - [legacy/login.php](../legacy/login.php) (auth).
   - [legacy/buscar.php](../legacy/buscar.php) (búsqueda durante venta).
   - [legacy/facturacion.php](../legacy/facturacion.php) (insert de venta).
   - [legacy/filtrarArticulo.php](../legacy/filtrarArticulo.php) (intenta
     limpiar pero no es suficiente).

2. **Contraseñas en texto plano** ([legacy/login.php](../legacy/login.php)
   y [legacy/modulos/usuarios/editar.php](../legacy/modulos/usuarios/editar.php)).
   Cualquier filtración de la BD compromete a todos los operadores.

3. **Credenciales versionadas en el repositorio**:
   - [legacy/conexion.php](../legacy/conexion.php) tiene HOST/USER/PASS de
     producción.
   - [legacy/actualizar.php](../legacy/actualizar.php) trae IP, usuario
     `root2` y contraseña del servidor central remoto.
   - Histórico ya hubo un token de Mapbox commiteado en el build de
     `testURL/` (Push Protection lo detectó).

4. **Sin enforcement de roles**. La estructura `roles` /
   `usuario_rol_puntoventa` existe pero el código no la consulta antes
   de servir cada acción. Cualquier usuario logueado puede ejecutar
   cualquier `?menu=`.

5. **Sin CSRF tokens** en ningún form. Acciones críticas (eliminar
   ticket, ajuste de saldo, retiro de efectivo) son disparables vía GET.

## Alto

6. **Sesión sin `session_regenerate_id()`** después de login → riesgo de
   _session fixation_.

7. **Sin rate limiting** en login → fuerza bruta trivial.

8. **Validación del lado cliente** en muchos forms (precio, cantidad)
   sin re-verificación en server.

9. **Datos serializados a mano** en `ventas.articulos`
   (`barcode/qty/desc/price/total*`). Imposible indexar, frágil ante
   cambios de formato. Debería ser una tabla `venta_items` normalizada.

10. **Tablas duplicadas / poco claras**: `cajas`, `cajav`, `cajaz`
    tienen estructuras parecidas pero usos distintos. Sin documentación
    explícita en BD.

## Medio

11. **Lógica + presentación + SQL en el mismo archivo** (`facturacion.php`
    >1500 líneas mezcla todo). Imposible testear unidades aisladas.

12. **Sin sistema de migraciones**: solo hay `1.0.sql` y `2.0.sql`. Cualquier
    cambio reciente está aplicado a mano en producción.

13. **Sin Composer / autoload** → cada archivo hace `include` manual de
    `conexion.php` y `funciones.php`.

14. **Sin tests automatizados** en ningún nivel.

15. **Bootstrap 5.2.0-beta1** (versión beta vieja). Conviene actualizar a
    Bootstrap 5.3+ estable o migrar a un sistema de UI con la
    reescritura.

16. **jQuery 3.6.0 + AJAX en strings concatenados**: difícil de mantener
    y propenso a XSS al insertar HTML devuelto desde el server.

17. **Códigos hardcodeados** que mezclan dominio y configuración:
    - Cliente "Consumidor Final" = `id = 1`.
    - Área "comanda" = `id = 8`.
    - Códigos rápidos `711, 688, 1337, 710, 709, 697`.
    - Instagram, Facebook, WhatsApp del local en [ticket.php](../legacy/ticket.php).

18. **Sin logging ni auditoría**: no se puede reconstruir quién eliminó
    un ticket o por qué un saldo cambió.

19. **Sin backups automáticos** documentados.

20. **Despliegue manual por FTP** (presunto): sin pipeline, sin staging.

## Bajo / observaciones

21. `assets/lib/` trae copias de Font Awesome y MetisMenu en vez de
    instalarse vía npm (más peso en el repo, sin versionado claro).

22. Muchas variantes de _alert_ (`alert(...)`, redirects con `script`)
    que harían imposible un test E2E sin rehacerlas.

23. Carpeta `cgi-bin/` dentro de `legacy/` — restos del hosting; no es
    código de aplicación, se puede eliminar.

24. No hay separación entre _entorno dev / staging / prod_ — se trabaja
    directo contra producción.
