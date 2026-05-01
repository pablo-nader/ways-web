# TODO — Plan de features sugerido

Cada feature es **vertical** (toca front + back + DB) salvo que se indique
lo contrario. El orden propuesto va de menor a mayor riesgo y dependencia.

> Convención: `[F]` = backend (.NET), `[W]` = frontend (React),
> `[I]` = infraestructura, `[D]` = base de datos / migración.

---

## Fase 0 — Infra & cimientos

- [x] Estructura de repo (`wAIs/`, `backend/`, `frontend/`, `docs/`).
- [x] `docker-compose` con `db`, `api`, `web`.
- [x] Esqueleto modular monolith con módulos `Identity`, `Catalog`, `Sales`.
- [x] Esqueleto React + Vite + TS + MUI con tema base.
- [x] Tests scaffolding: xUnit (back), Vitest + Playwright (web).
- [ ] CI en GitHub Actions: lint + tests + build de imágenes.
- [ ] Pre-commit hooks (gitleaks, format).
- [ ] Healthchecks reales en `/health` y `/health/ready` de la API.

## Fase 1 — Identidad y acceso

- [x] [F] Módulo `Identity`: entidades `User`, `Role`, `Client`, `Company`,
      `Branch`, `RefreshToken` y tablas pivote `UserClientRole` /
      `UserCompanyRole` / `UserBranchRole`.
- [x] [F] Endpoints de auth (`/api/identity/auth/...`):
      `register`, `login` (JWT HS256, 15 min), `refresh` (cookie HttpOnly
      `wais_refresh` + rotación), `logout`, `forgot-password`,
      `reset-password`, `select-branch`, `select-admin-context`, `me`.
- [x] [F] Hash de contraseñas con `BCrypt.Net-Next` (workFactor 11).
- [x] [F] Middleware `JwtBearer` + políticas (`AnyAuthenticated`,
      `DeveloperOnly`, `ClientAdminOrDeveloper`).
- [x] [F] Endpoint `GET /api/identity/me` con scopes (sucursales y clientes
      administrados).
- [x] [F] Panel **Developer**: CRUD `Client` / `Company` / `Branch` +
      asignación / revocación de `ClientAdmin`.
- [x] [F] Panel **ClientAdmin** (scoped a su `clientId`): alta de usuarios
      operativos, asignación / revocación de roles por sucursal,
      activar/desactivar.
- [x] [F] `/api/dashboard` "hola mundo" protegido como sanity check.
- [x] [W] Páginas: Login, Register, ForgotPassword, ResetPassword,
      SelectBranch, SelectAdminContext, Dashboard.
- [x] [W] Layout principal autenticado (`AppShell` con AppBar + menú de
      cuenta + cambio de sucursal / cliente admin).
- [x] [W] Cliente HTTP con interceptor de token + refresh automático en
      401 + cookie HttpOnly.
- [x] [W] Store `useAuthStore` (Zustand, token solo en memoria) +
      `AuthProvider` que rehidrata vía `/refresh` al cargar.
- [x] [W] Guards de rutas: `ProtectedRoute`, `DeveloperRoute`,
      `ClientAdminRoute`, `BranchRequiredRoute`.
- [x] [W] Pantallas Developer (`/developer/clients`, detalle de cliente
      con companies / branches / asignación de admins).
- [x] [W] Pantalla ClientAdmin (`/admin/users` con alta + roles inline).
- [x] [F+W] Selección de punto de venta multi-local en sesión/JWT
      (claim `branchId`, rotación de refresh al cambiar).
- [x] Tests: backend xUnit (12 unit + 7 integration con Testcontainers
      defensivos), frontend Vitest (7) + scaffolding Playwright.
- [x] ADR `0007-auth-token-strategy.md`.

## Fase 2 — Catálogo (lectura)

- [ ] [F] Módulo `Catalog`: `Product`, `Brand`, `Group`, `Supplier`,
      `Area`, `Barcode`.
- [ ] [F] Endpoints `GET /api/v1/catalog/products` (paginado + filtros).
- [ ] [F] Endpoint `GET /api/v1/catalog/products/{id}`.
- [ ] [F] Endpoint `GET /api/v1/catalog/products/by-barcode/{code}`.
- [ ] [W] Pantalla de listado de artículos con `DataGrid` (MUI X).
- [ ] [W] Detalle de artículo (read-only).
- [ ] [F] Migraciones EF para schema `catalog`.

## Fase 3 — Catálogo (escritura)

- [ ] [F] CRUD de `Product` (alta, edición, soft delete, restore).
- [ ] [F] CRUD de `Brand`, `Group`, `Supplier`, `Area`.
- [ ] [F] Alta y baja de códigos de barra adicionales.
- [ ] [F] Validaciones de unicidad (FluentValidation).
- [ ] [W] Forms de alta/edición con React Hook Form + Zod.
- [ ] [W] Modal de gestión de códigos de barra.
- [ ] [F] Tests unitarios + de integración del módulo.

## Fase 4 — Stock e inventario

- [ ] [F] Módulo `Inventory` (puede compartir DbContext con `Catalog`
      o vivir aparte; ver ADR-0007 cuando se decida).
- [ ] [F] Reportes: stock total valuado, sin stock, bajo mínimo.
- [ ] [W] Dashboard de stock con gráficos (Recharts).
- [ ] [F] Movimientos de stock (entrada manual, ajuste).

## Fase 5 — Clientes y cuenta corriente

- [ ] [F] Módulo `Customers` (o submódulo en `Identity`).
- [ ] [F] CRUD de cliente (con `acuerdo`, `lista` de precios).
- [ ] [F] Estado de cuenta corriente (extracto por período).
- [ ] [F] Pago a cuenta + ajuste manual.
- [ ] [W] Pantalla de cliente + estado de cuenta.

## Fase 6 — Ofertas

- [ ] [F] Reglas de oferta por artículo (hora / fecha / cantidad).
- [ ] [F] Reglas de oferta por grupo (cantidad agregada / directa).
- [ ] [F] Motor de cálculo aislado y testeado a fondo.
- [ ] [W] UI para configurar ofertas.

## Fase 7 — Ventas / POS (módulo central)

- [ ] [F] Módulo `Sales`: `Sale`, `SaleItem`, `SaleType` (1..5).
- [ ] [F] Carrito server-side opcional + carrito client-side (Zustand).
- [ ] [F] Endpoint `POST /api/v1/sales` (con validación de pago, vuelto,
      acuerdo, stock).
- [ ] [F] Eventos de dominio: `SaleCompleted` → `Inventory` descuenta
      stock; `Customers` actualiza saldo.
- [ ] [W] Pantalla de venta con atajos de teclado (F9, F10, +, −,
      códigos rápidos), búsqueda de cliente, búsqueda de producto.
- [ ] [W] Lectura de barcode (input USB que actúa como teclado +
      `html5-qrcode` para webcam).
- [ ] [W] Plantilla de impresión térmica (80 mm, `@page`, `window.print`).
- [ ] [F+W] Reimpresión y duplicado.
- [ ] [F+W] Devoluciones (`SaleType=2`).

## Fase 8 — Caja y gastos

- [ ] [F] Módulo `Cashbox`: `CashClose`, `Expense`, `CashWithdrawal`.
- [ ] [F] Cierre diario por punto de venta.
- [ ] [F] Cierre Z auditable.
- [ ] [W] UI de caja diaria con desglose por categoría y medio de pago.
- [ ] [W] Listado de gastos + alta.

## Fase 9 — Reportes y estadísticas

- [ ] [F] Módulo `Reporting`: vistas SQL / lecturas read-only.
- [ ] [W] Dashboards con Recharts: ventas por día/semana/categoría.
- [ ] [F+W] Exportación a CSV / XLSX / PDF.

## Fase 10 — Integraciones

- [ ] [F] Integración AFIP (WSFE/WSFEv1) para facturación electrónica.
- [ ] [F] Notificaciones (email + WhatsApp) sobre cierre de cuenta y
      tickets.
- [ ] [F+W] Sincronización entre locales (reemplazo de `actualizar.php`).
- [ ] [F] API pública con OpenAPI versionada (v2 si hace falta).

## Fase 11 — Operación y producción

- [ ] [I] Pipeline de despliegue (GitHub Actions → registry → host).
- [ ] [I] Migrar de `docker-compose` a algo administrado (Docker Swarm,
      Kubernetes, o servicio managed) — solo cuando sea necesario.
- [ ] [I] Backups automáticos de Postgres + retención.
- [ ] [I] Sentry / OpenTelemetry collector configurado.
- [ ] [I] Política de secretos (Key Vault / Doppler / Vault).
- [ ] [I] Apagar y archivar `legacy/` cuando todos los módulos hayan
      migrado y se haya validado en convivencia.

---

## Backlog técnico (transversal)

- [ ] Generación de cliente TS desde OpenAPI (Kiota, openapi-typescript).
- [ ] i18n (`react-i18next`) para soporte futuro de inglés/portugués.
- [ ] Modo oscuro en MUI.
- [ ] Soporte offline (Service Worker + IndexedDB) para el POS.
- [ ] Métricas de performance (Web Vitals + APM).
- [ ] Documentar runbooks operativos en `docs/runbooks/`.
