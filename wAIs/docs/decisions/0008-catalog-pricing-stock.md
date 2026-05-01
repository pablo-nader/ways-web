# 0008 — Catalog: pricing, availability and stock

Status: Accepted (2026-05).

## Context

El módulo `Catalog` gestiona productos para todos los clientes (multi-tenant
por `clientId`). La solución original PHP no separaba claramente padrones
globales de los específicos por cliente, mezclaba precios y costos en una
única tabla y no tenía un audit log de stock confiable.

Necesitamos:

1. Padrones globales reutilizables entre clientes (alícuotas IVA, unidades
   de medida, presentaciones).
2. Padrones por cliente (marcas, grupos jerárquicos, unidades de negocio,
   listas de precios).
3. Un producto con N marcas y N grupos, presentación + cantidad por
   presentación, costo y venta, con precios por lista de precios.
4. Códigos de barra **globalmente únicos** (un EAN no puede pertenecer a
   dos productos distintos en todo el sistema).
5. Disponibilidad opcional por empresa y por sucursal.
6. Stock por sucursal con tope de stock mínimo y reposición mínima, y
   posibilidad —por sucursal— de admitir stock negativo.
7. Un audit log inmutable de cualquier movimiento de stock.

## Decisión

### Alcance de los padrones

- **Globales (Developer-only):** `TaxRate`, `UnitOfMeasure`,
  `Presentation`. Endpoints `GET` para todos los autenticados, `POST`/
  `PUT`/`DELETE` sólo `DeveloperOnly`. Soft-delete con
  `DeletedAt` / `DeletedBy`.
- **Por cliente (`ClientAdminOrDeveloper`):** `Brand`, `Group` (con
  `parentGroupId`), `BusinessUnit`, `PriceList`. Filtrados por `clientId`
  en todas las queries y mutaciones; soft-delete con auditoría.

### Producto

- Soft-deletable, único por `(ClientId, Code)`.
- Relaciones N:N con `Brand` y `Group` mediante tablas pivote
  (`ProductBrand`, `ProductGroup`).
- Soporta `IsWeightVariable` para productos pesables.
- `MinimumStock` y `MinimumOrderQuantity` (sugerencia de reposición) viven
  en el producto, no en el stock por sucursal: la sucursal hereda el
  mínimo del producto (en `Stock.MinimumStock` se cachea para reportes).
- **Crear un producto requiere una `PriceList` predeterminada** (`IsDefault`
  = true) para el cliente: se obliga a setear el precio inicial en esa
  lista en la misma operación. Si no existe, la API rechaza con
  `MissingDefaultPriceList`.

### Códigos de barra

- Tabla `ProductBarcode` con `Barcode`, `BarcodeType`
  (`Ean8` / `Ean13` / `Code128` / `Custom` / `Scale`) e `IsPrimary`.
- **Unicidad global:** índice único filtrado
  `HasIndex(x => x.Barcode).IsUnique().HasFilter("\"DeletedAt\" IS NULL")`
  para que la baja lógica libere el código.
- Tipo `Scale` reservado para barcodes de balanza con peso embebido
  (consume sólo el prefijo del producto).

### Disponibilidad

- `ProductCompanyLink` y `ProductBranchLink` son tablas opt-in.
- Si un producto **no tiene filas** en esas tablas, está disponible para
  todas las empresas / sucursales del cliente.
- Si tiene al menos una fila, sólo se considera disponible en las
  empresas / sucursales explícitamente listadas.
- Esta semántica permite un onboarding cómodo (todo disponible por
  defecto) y restricciones quirúrgicas cuando hace falta.

### Listas de precios y redondeo

- `PriceList` por cliente con `DefaultMarginPercent` y `RoundingAmount`
  opcional. Sólo una lista puede ser `IsDefault` por cliente: setear una
  como default automáticamente desactiva el flag en las demás.
- No se puede borrar la lista predeterminada (forzá primero hacer otra
  default).
- `PriceListItem` permite override por sucursal (`BranchId` nullable). Al
  guardar un precio:
  1. Se calcula `Price = ceil(rawPrice / RoundingAmount) * RoundingAmount`
     usando `Math.Ceiling` (el cliente Web hace lo mismo en
     `roundUpToMultiple`).
  2. `PriceBeforeRounding` se persiste para trazabilidad.
  3. Se inserta una fila en `PriceListItemHistory` (append-only) con
     `Price`, `PriceBeforeRounding`, `EffectiveAt`, `CreatedBy`.

### Stock y movimientos

- Tabla `Stock` con PK compuesta `(ProductId, BranchId)` y `Quantity`,
  `MinimumStock`.
- Tabla `StockMovement` (append-only) con `MovementType`
  (`InitialEntry`, `ManualIn`, `ManualOut`, `PurchaseReceipt`,
  `SaleOut`, `Transfer`), `Quantity`, `QuantityBefore`, `QuantityAfter`,
  `Notes`, `CreatedAt`, `CreatedBy`.
- El handler `AdjustStockCommand` lee
  `Branch.AllowNegativeStock` (vía cross-module read del
  `IdentityDbContext`, autorizado por `InternalsVisibleTo`):
  - Si `false` y el ajuste deja saldo negativo → rechaza con
    `NegativeStockNotAllowed`.
  - Si `true` → permite saldo negativo y lo registra igual.
- En esta fase sólo se exponen ajustes manuales
  (`InitialEntry` / `ManualIn` / `ManualOut`); las ventas y compras
  emitirán los suyos cuando se implemente Fase 7 / 8.

### Errores

- Excepciones del módulo (`CatalogException`) implementan el
  `ICodedError` compartido con los códigos:
  `not_found`, `conflict`, `forbidden`, `bad_request`,
  `code_exists`, `barcode_in_use`, `negative_stock`,
  `missing_default_price_list`, `cycle`.
- El `IdentityExceptionHandler` mapea cualquier `ICodedError` a su
  `HttpStatus` correspondiente, así no hay middleware duplicado por
  módulo.

## Consecuencias

- Padrones globales requieren coordinación con Developer pero garantizan
  consistencia (ej.: misma alícuota IVA en todo el sistema).
- El historial de precios crece de forma append-only: aceptable mientras
  el throughput sea bajo; se puede mover a un sink columnar si crece.
- La lectura cross-module al `IdentityDbContext` mantiene a `Branch` como
  fuente de verdad de la configuración operativa, sin replicar el flag.
- Frontend y backend comparten la fórmula de redondeo
  (`Math.Ceiling(price / step) * step`) testeada en ambos lados.
