# Documentación de WAYS (`legacy/`)

Documentación técnica exhaustiva del sistema **WAYS** — POS / facturación /
gestión de stock implementado en PHP procedural y MySQL, residente en la
carpeta [legacy/](../legacy/).

## Contenido

1. [Visión general](./00-vision-general.md)
   Stack, arquitectura, roles, locales, conceptos del dominio.
2. [Esquema de base de datos](./01-base-de-datos.md)
   Tablas, columnas, FKs, evolución v1.0 → v2.0.
3. [Routing y layout](./02-routing-y-layout.md)
   `index.php` como dispatcher, mapa `menu/opc → archivo`, navegación.
4. [Autenticación y sesiones](./03-autenticacion.md)
   Login, elección de local, claves de `$_SESSION`, modelo de roles.
5. [Módulo Facturación](./04-modulo-facturacion.md)
   Ventas, devoluciones, gastos, caja diaria, atajos de teclado.
6. [Módulo Artículos](./05-modulo-articulos.md)
   Alta, edición, códigos de barra, stock, marcas, grupos, proveedores.
7. [Módulo Usuarios y cuenta corriente](./06-modulo-usuarios.md)
   Clientes, vendedores, administradores, saldo, acuerdo, ajustes.
8. [Módulo Estadísticas](./07-modulo-estadisticas.md)
   Cierres Z, historial de cajas.
9. [Tickets e impresión](./08-tickets-impresion.md)
   `ticket.php`, `reTicket.php`, `ticketCC.php`, `ticketRetiro.php`,
   `imprimirArticulos.php`.
10. [Endpoints AJAX](./09-endpoints-ajax.md)
    `buscar.php`, `mostrar*.php`, `filtrar*.php`, `cargarCodigo.php`,
    `combos.php`.
11. [Sincronización remota (`actualizar.php`)](./10-sincronizacion.md)
12. [Reglas de negocio](./11-reglas-de-negocio.md)
    Ofertas, precios, stock, cuenta corriente, comandas.
13. [Riesgos y deuda técnica](./12-riesgos.md)
    SQL injection, contraseñas en texto plano, secretos commiteados, etc.
14. [Estado de implementación](./13-estado.md)
15. [Plan de migración a React + Vite + PHP modernizado](./14-migracion.md)

## Resumen ejecutivo en una línea

> WAYS es un POS multi-local procedural (PHP + MySQL) con cuenta corriente,
> ofertas (por hora/fecha/cantidad/grupo), impresión de tickets y un módulo
> de sincronización entre tienda local y servidor central.
> Está **funcional en producción** pero arrastra deuda crítica de seguridad
> y arquitectura que conviene atacar antes o durante una migración a un
> stack moderno (React + Vite en el front, PHP con Slim/Laravel en el back).
