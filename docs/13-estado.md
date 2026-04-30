# 13 — Estado de implementación

## Vista general

| Módulo                 | Cobertura funcional | Madurez                | Notas                                                |
| ---------------------- | ------------------- | ---------------------- | ---------------------------------------------------- |
| Login + multi-local    | 100 %               | Producción              | Sin hashing ni protección contra fuerza bruta.       |
| Facturación / Ventas   | 100 %               | Producción              | Lógica de pago, vuelto y devolución completas.       |
| Facturación / Gastos   | 100 %               | Producción              | Faltan reportes detallados.                          |
| Facturación / Caja     | 100 %               | Producción              | Permite eliminar/restaurar tickets, retiros.         |
| Artículos              | 100 %               | Producción              | Soporta multi-código de barra (v1.0).                |
| Stock                  | 100 %               | Producción              | Reportes básicos + impresión.                        |
| Marcas / Grupos / Proveedores | 100 %        | Producción              | CRUDs simples.                                       |
| Ofertas (artículo y grupo) | 100 %           | Producción              | Por hora, fecha, cantidad, grupo.                    |
| Clientes / Cuenta corriente | 100 %          | Producción              | Pagos, ajustes, reprecio.                            |
| Estadísticas (Z, cajas)| 90 %                | Producción              | Falta exportación a Excel/PDF.                       |
| Sincronización remota  | 60 %                | Frágil                  | Hardcoded, sin lock, sin auditoría.                  |
| Roles / RBAC           | 30 %                | Definido pero no enforzado | Tablas listas, código no consulta.                |
| Página por defecto     | —                   | Placeholder             | "Próximamente" en muchos `?menu` no implementados.   |
| Errores (403/404/500)  | 100 %               | Producción              | Páginas estilizadas.                                 |

## Funcionalidades faltantes / pendientes

- **Facturación electrónica AFIP** (CAE, factura A/B/C). No hay
  integración con WSFE/WSFEv1.
- **Pasarelas de pago** (MercadoPago, Modo, etc.). Las tarjetas se
  registran como monto pero sin captura real.
- **Email / WhatsApp transaccional** (envío de ticket, recordatorios de
  cuenta corriente). El número de WhatsApp del local existe sólo como
  texto en el ticket.
- **Reportes exportables** (XLSX/CSV/PDF) más allá del HTML imprimible.
- **Backoffice multi-empresa**: hoy todo asume un único `usuarios`/
  `articulos`/`puntos_venta`. Para servir varios comercios habría que
  pensar tenancy.
- **Auditoría / logs** (quién cambió un precio, quién eliminó un
  ticket).
- **Carrito guardado más allá de la sesión PHP** (si se cierra el
  navegador se pierde).
- **API pública** para que otros frontends (móvil, web pública) consuman
  el catálogo o realicen ventas.
- **Inventario por lote / vencimientos** (solo se maneja `existencia`
  total).

## Funcionalidades implementadas pero a revisar

- Formato serializado de `ventas.articulos` → migrar a tabla
  normalizada.
- Hardcodes de "comanda" (`id_area=8`) y "Consumidor Final" (`id=1`) →
  configurables.
- Reglas de oferta exclusivas → revisar si el negocio quiere combinarlas.
- `actualizar.php` → reemplazar por una solución basada en API + jobs.
