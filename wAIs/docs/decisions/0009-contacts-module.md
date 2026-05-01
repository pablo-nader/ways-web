# 0009 — Módulo `Contacts` unificado (clientes y proveedores)

- **Status**: Accepted
- **Date**: 2026-05-01
- **Context**: Fase 5

## Contexto

El TODO original dividía clientes (Fase 5) y proveedores (implícito en
`Sales`/compras). Al diseñar el alta integral del padrón comercial nos
encontramos con que ambas figuras comparten el grueso de los datos
(razón social, CUIT/CUIL, condición fiscal, dirección, contactos
telefónicos, personas de contacto). Mantenerlas en entidades separadas
duplicaría tablas, validaciones y UI sin ganancia funcional, además de
complicar los casos donde un mismo CUIT actúa simultáneamente como
cliente y proveedor (consignaciones, intercambio).

## Decisión

Crear un módulo nuevo **`WAIs.Modules.Contacts`** con su propio schema
PostgreSQL `contacts` y un modelo unificado:

- **`Contact`** (entidad base) con flags `IsCustomer` / `IsSupplier`
  (al menos uno debe ser `true`). Lleva todos los datos comunes:
  identificación fiscal, dirección, teléfonos, redes sociales básicas,
  notas, soft delete (`DeletedAt`/`DeletedBy`).
- **`CustomerExtension`** (1:1 con `Contact`, PK = `ContactId`) para los
  campos exclusivos de cliente: `CustomerCategoryId`,
  `DefaultPriceListId`, `PaymentTermId`, `CreditLimit`, redes sociales
  comerciales (Instagram, Facebook, WhatsApp, TikTok, otras), notas de
  facturación.
- **`SupplierExtension`** (1:1 con `Contact`, PK = `ContactId`) para los
  campos exclusivos de proveedor: `OrderPickupDays` y `DeliveryDays`
  como bitmask (`[Flags] enum ContactDaysOfWeek`), `LeadTimeDays`,
  `MinimumOrderAmount`, `PaymentTermId`, `Notes`.
- **`ContactPerson`** (N por `Contact`) con `Name`, `Role` (string libre
  en esta etapa; podría evolucionar a un padrón en el futuro), `Phone`,
  `Email`, `IsActive`.
- **`SupplierPaymentAccount`** (N por `Contact` cuando es proveedor):
  CBU / CVU / Alias, banco, titular, CUIT del titular, marca
  `IsDefault` (única por contacto).
- **`ProductSupplier`** (N:N entre `Catalog.Product` y `Contact`
  proveedor) con `SupplierProductCode`, `CostPrice`, `IsPreferred`
  (única por producto), `LeadTimeDays`, `LastPurchaseDate`, `Notes`.
- Padrones por cliente: **`PaymentTerm`** (con `DaysNet`) y
  **`CustomerCategory`**, ambos con índice único `(ClientId, Code)` y
  soft delete.

### Por qué un campo `FiscalCondition` único

La condición fiscal afecta cómo se factura, no si la entidad es cliente
o proveedor: un Responsable Inscripto puede ser ambas cosas a la vez.
Mantenerlo en el `Contact` evita duplicaciones cuando el mismo padrón
opera en ambos roles.

### Validación de CUIT/CUIL

Se implementa `FiscalIdentifier.IsValid` / `Normalize` con la rutina
oficial de AFIP (módulo 11 con multiplicadores
`5,4,3,2,7,6,5,4,3,2`). Normaliza siempre a 11 dígitos sin separadores
antes de persistir; rechaza valores con dígito verificador inválido.

### Cross-module hacia Catalog

`ProductSupplier` necesita validar la existencia del producto. Se
agregó un `[InternalsVisibleTo("WAIs.Modules.Contacts")]` en el
`AssemblyInfo` de Catalog y una `ProjectReference` desde Contacts a
Catalog. El handler inyecta `CatalogDbContext` para la validación, sin
acoplamiento de dominio en el modelo (ProductSupplier guarda solo
`ProductId`).

## API resumida

Todos bajo política `IdentityPolicies.ClientAdminOrDeveloper`:

- `GET/POST/PUT/DELETE /api/contacts/clients/{clientId}/payment-terms`
- `GET/POST/PUT/DELETE /api/contacts/clients/{clientId}/customer-categories`
- `GET (paginado, filtros tipo/búsqueda) / POST / GET / PUT / DELETE
  /api/contacts/clients/{clientId}/contacts[...]`
- `GET/POST/PUT/DELETE
  /api/contacts/clients/{clientId}/contacts/{contactId}/persons[...]`
- `GET/POST/PUT/DELETE +
  POST /default
  /api/contacts/clients/{clientId}/contacts/{contactId}/payment-accounts[...]`
- `GET/PUT/DELETE
  /api/contacts/clients/{clientId}/products/{productId}/suppliers[...]`
  y `GET .../contacts/{contactId}/products`.

## Frontend

- `frontend/src/features/contacts/` con `api/contactsApi.ts`,
  pantallas `ContactsPage` (listado con tabs Todos/Clientes/Proveedores
  + búsqueda + paginación), `ContactFormPage` (tabs General/Cliente/
  Proveedor con bitmask de días para retiro y entrega) y los padrones
  `PaymentTermsPage` y `CustomerCategoriesPage`.
- Menú "Contactos" en `AppShell` para `ClientAdmin` / `Developer`.

## Consecuencias

- **Positivas**: un solo CRUD, una sola fuente de verdad para CUIT,
  cero duplicación de validaciones, soporte natural para el caso
  cliente↔proveedor. La lista paginada filtra por `IsCustomer` /
  `IsSupplier` con índices dedicados.
- **Negativas**: el modelo gana algo de complejidad (tres entidades
  para conceptualmente "uno"), pero la 1:1 mantiene cada extensión
  perfectamente ortogonal y permite eliminarla cuando se desactiva el
  rol correspondiente.
- **Compromisos a futuro**: `ContactPerson.Role` queda como string
  libre; si crece la necesidad podemos promoverlo a un padrón. La
  validación de CBU (22 dígitos + dígitos verificadores AR) hoy se
  apoya solo en longitud y free-form; se agregará cuando se conecte el
  módulo Pagos.
