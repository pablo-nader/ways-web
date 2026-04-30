# 10 — Sincronización remota (`actualizar.php`)

[legacy/actualizar.php](../legacy/actualizar.php) es un script manual que
sincroniza el catálogo de **artículos** entre la instancia local del local
y un servidor central. Se invoca desde `?menu=actualizar` (sin opc).

## Conexiones

- **Remota**: `mysqli_connect('152.171.159.179', 'root2', '<password>',
  'ways')` — IP, usuario y contraseña **hardcodeados** (riesgo, ver
  [12-riesgos.md](./12-riesgos.md)).
- **Local**: `mysqli_connect('localhost', 'root', '', 'ways')`.

## Algoritmo

```text
max_id = SELECT MAX(ID) FROM remoto.articulos
para id en 1..max_id:
    art_remoto = SELECT * FROM remoto.articulos WHERE ID = id
    art_local  = SELECT * FROM local.articulos  WHERE ID = id
    si art_local no existe:
        INSERT INTO local.articulos (...) VALUES (...todos los campos del remoto...)
    si existen ambos y son distintos:
        UPDATE local.articulos SET ... WHERE ID = id
```

- Sólo trabaja sobre `articulos` (no toca `codigos_barra`, `marcas`,
  `grupos`, `proveedores`, etc.).
- **Nunca borra** ítems locales que no estén en remoto.
- No usa transacciones ni control de conflictos por fecha — el último
  que escribe gana.
- Salida: alertas HTML (`<script>alert(...)</script>`) por cada acción.

## Riesgos / limitaciones

- IP, usuario y contraseña del servidor remoto en el código.
- No funciona detrás de NAT si la IP cambia.
- Sin ventana de mantenimiento ni lock: si dos locales sincronizan al
  mismo tiempo, pueden pisarse.
- Sin auditoría: no queda registro de qué cambió ni cuándo.
- Sólo importa, no exporta cambios locales hacia el central (a menos que
  el "central" sea otra instancia que también corre esto).

> Es un buen candidato a reemplazo por una API REST con polling/webhooks
> o por un job programado, ver [14-migracion.md](./14-migracion.md).
