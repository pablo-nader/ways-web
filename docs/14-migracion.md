# 14 — Plan de migración

> Frontend objetivo: **React + Vite + TypeScript**.
> Backend: **se mantiene PHP**, pero se moderniza.

El objetivo es **modernizar sin parar la operación**: WAYS está hoy en
producción y no se puede apagar de un día para otro. La estrategia es
incremental (_strangler fig pattern_).

---

## 14.1 Arquitectura objetivo

```
┌──────────────────────────────────────┐         JSON / HTTPS         ┌─────────────────────────────────────┐
│  Frontend (SPA)                      │ ───────────────────────────▶ │  Backend PHP (API REST)             │
│  React 18 + Vite + TypeScript        │                              │  Slim 4  o  Laravel 11              │
│  React Router v6/v7                  │ ◀─────────────────────────── │  PDO + sentencias preparadas        │
│  TanStack Query (cache de red)       │                              │  Migraciones versionadas            │
│  Zustand (estado de ticket en curso) │                              │  Auth con JWT o cookies HttpOnly    │
│  shadcn/ui o Mantine + Tailwind      │                              │  Roles/permisos enforzados          │
│  React Hook Form + Zod               │                              │                                     │
│  Vitest + Playwright                 │                              │  PHPUnit / Pest                     │
└──────────────────────────────────────┘                              └─────────────────────────────────────┘
                                                                                        │
                                                                                        ▼
                                                                                     MySQL
```

- **Misma base MySQL** durante toda la transición (sin migración de
  datos hasta el final).
- **Backend nuevo** convive con los `.php` viejos bajo distintas rutas
  (`/api/v1/*` vs. `/legacy/*`).
- **Frontend nuevo** se sirve estáticamente (build de Vite) bajo
  `/app/`.
- Las cajas siguen usando WAYS legacy hasta que el módulo equivalente
  esté listo en la SPA y validado.

---

## 14.2 Stack frontend recomendado

| Capa                     | Recomendación                  | Alternativa                       |
| ------------------------ | ------------------------------ | --------------------------------- |
| Bundler / dev server     | **Vite**                       | Next.js (sólo si se necesita SSR) |
| Lenguaje                 | **TypeScript**                 | JavaScript (peor opción).         |
| Router                   | **React Router v6/v7**         | TanStack Router.                  |
| Cache de datos           | **TanStack Query**             | SWR.                              |
| Estado local             | **Zustand** (especial para el _carrito_ en RAM) | Redux Toolkit, Jotai. |
| UI                       | **shadcn/ui + Tailwind**       | Mantine, MUI.                     |
| Formularios + validación | **React Hook Form + Zod**      | Formik + Yup.                     |
| Tablas pesadas (artículos, ventas, cuenta corriente) | **TanStack Table** | AG Grid (más caro).      |
| Gráficos (estadísticas)  | **Recharts**                   | Chart.js, ApexCharts.             |
| Atajos de teclado        | **react-hotkeys-hook**         | Mousetrap.                        |
| Impresión de tickets     | Plantillas HTML/CSS específicas + `window.print()` o `react-to-print` | Generar PDF con `pdfmake`. |
| Códigos de barra         | `react-barcode` (render), `html5-qrcode` (scan webcam) | ZXing.   |
| i18n (futuro)            | `react-i18next`                | FormatJS.                         |
| Tests                    | **Vitest + React Testing Library + Playwright** | Jest + Cypress.  |
| Lint / formato           | ESLint + Prettier              | Biome.                            |

### Estructura sugerida

```
ways-app/                   ← repo nuevo
├── apps/
│   └── pos-web/            ← React + Vite (reemplazo gradual)
│       ├── src/
│       │   ├── features/
│       │   │   ├── auth/
│       │   │   ├── ventas/
│       │   │   ├── articulos/
│       │   │   ├── usuarios/
│       │   │   ├── cuenta-corriente/
│       │   │   ├── caja/
│       │   │   └── estadisticas/
│       │   ├── shared/     ← componentes UI, hooks, utils
│       │   └── api/        ← cliente TS tipado (OpenAPI)
│       └── vite.config.ts
├── packages/
│   ├── ui/                 ← componentes compartidos (futuro)
│   └── api-types/          ← tipos generados desde OpenAPI
├── server/                 ← back PHP (Slim 4 / Laravel)
│   ├── public/
│   ├── src/
│   ├── database/migrations/
│   └── tests/
└── legacy/                 ← WAYS actual, montado en /legacy
```

---

## 14.3 Stack backend recomendado (PHP modernizado)

Dos opciones razonables:

### Opción A — **Slim 4** (microframework)

- **Pros**: muy ligero, rápido de adoptar viniendo de procedural; bajo
  acoplamiento; se puede montar al lado del legacy sin romper nada.
- **Contras**: hay que armar a mano lo que Laravel trae out-of-the-box
  (auth, migraciones, queues).
- **Cuándo elegirlo**: si el equipo es chico (1-2 personas) y no querés
  un framework grande encima.

Plantilla mínima:

```text
server/
├── public/index.php        ← bootstrap Slim
├── src/
│   ├── Domain/             ← Articulo, Venta, Cliente, Oferta…
│   ├── Application/        ← UseCases (RegistrarVenta, AgregarItem…)
│   ├── Infrastructure/
│   │   ├── Persistence/    ← Repos PDO
│   │   └── Auth/           ← JWT + middleware
│   └── Http/
│       ├── Controllers/
│       └── Middleware/
├── config/
└── database/migrations/    ← Phinx
```

Dependencias clave (Composer):

- `slim/slim` + `slim/psr7`
- `php-di/php-di` (DI)
- `vlucas/phpdotenv`
- `firebase/php-jwt` (o `lcobucci/jwt`)
- `robmorgan/phinx` o `doctrine/migrations`
- `monolog/monolog`
- `phpunit/phpunit` o `pestphp/pest`

### Opción B — **Laravel 11** (full-stack)

- **Pros**: Eloquent + Migrations + Sanctum + Queue + Mail + Storage +
  Tinker. Acelera muchísimo si el sistema va a crecer (multi-tenant,
  jobs, notificaciones, AFIP).
- **Contras**: mayor curva, más kilos, opina sobre cómo organizar.
- **Cuándo elegirlo**: si el roadmap incluye facturación electrónica
  AFIP, cuentas corrientes complejas, multi-empresa, notificaciones.

Para WAYS, dado el roadmap probable (AFIP, multi-tenant, notificaciones),
**Laravel 11 es la apuesta más segura** a mediano plazo.

### Opción C — _Sólo refactor_ (mínimo esfuerzo)

Mantener PHP procedural pero, sin framework:

1. Mover credenciales a `.env` (`vlucas/phpdotenv`).
2. Migrar todas las queries a **PDO con sentencias preparadas**.
3. Hashear contraseñas existentes (`password_hash` + lazy rehash en login).
4. Convertir cada `*.php` que devolvía HTML en un endpoint que devuelva
   **JSON** y aceptar **CSRF tokens**.
5. Centralizar middleware de auth y CORS.

Bajo esfuerzo, alto impacto en seguridad. Útil como **paso 0** antes de
introducir Slim/Laravel.

---

## 14.4 Roadmap recomendado por fases

### Fase 0 — Higiene (1-2 semanas)

- Crear `.env` y sacar credenciales de `conexion.php` y `actualizar.php`.
- Hashear contraseñas (`password_hash`/`password_verify`) con lazy
  rehash transparente en login.
- Migrar las 5-10 queries más críticas a `PDO::prepare` (login, búsqueda
  por barcode, insert de venta, cuenta corriente).
- Quitar `cgi-bin/` del repo.
- Configurar Git serio: ramas (`main`, `develop`), PRs, protección de
  `main`, CODEOWNERS.
- **Rotar el token de Mapbox** (ya estaba expuesto en commits previos).

### Fase 1 — Cimientos del nuevo backend (2-4 semanas)

- Levantar `server/` (Slim 4 _o_ Laravel) en `/api/v1/`.
- Configurar autenticación (Sanctum si Laravel; JWT si Slim).
- Definir un primer endpoint de prueba: `GET /api/v1/me`.
- Generar `OpenAPI` (con `zircote/swagger-php` o nativo de Laravel).
- Migrations iniciales que **describan el schema actual** (sin
  modificarlo todavía) → permite reproducir la BD en dev/CI.

### Fase 2 — Cimientos del nuevo frontend (2 semanas)

- `pnpm create vite pos-web --template react-ts`.
- Tailwind + shadcn/ui + React Router + TanStack Query.
- Implementar login + selector de local + layout base con menú lateral.
- Conectar contra `/api/v1/`.
- Servir el build bajo `/app/` en el mismo dominio.

### Fase 3 — Migración por módulos (incremental)

Orden sugerido (de menor a mayor riesgo de negocio):

1. **Catálogo**: Marcas, Grupos, Proveedores (CRUDs simples).
2. **Artículos** + códigos de barra + stock (lectura primero, escritura
   después).
3. **Clientes** + cuenta corriente (lectura, después pagos y ajustes).
4. **Estadísticas / cierres Z / historial de cajas** (sólo lectura).
5. **Gastos**.
6. **Ventas / facturación**: el módulo más crítico. Conviene migrarlo
   _último_ y con doble pasada (paralelo legacy + nuevo durante un par
   de semanas).
7. **Caja diaria** (depende de ventas y gastos).
8. **Sincronización remota**: reemplazar `actualizar.php` por un job
   (cron + endpoint REST) con auditoría.

Para cada módulo:

- Crear endpoints `GET/POST/PUT/DELETE` con validación (`Zod` en front,
  `respect/validation` o Laravel Validator en back).
- Crear pantallas React.
- Apagar (no eliminar todavía) la pantalla legacy equivalente.
- Mantener logs de comparación en paralelo.

### Fase 4 — Limpieza y mejoras

- Normalizar `ventas.articulos` → tabla `venta_items`.
- Implementar enforcement real de `roles` / `usuario_rol_puntoventa`.
- Auditoría: tabla `audit_log` con quién hizo qué y cuándo.
- Reportes exportables (Excel/PDF).
- AFIP: integración con WSFE/WSFEv1 (Laravel + paquete
  `afipsdk/afip-php` u otro).
- Notificaciones por email/WhatsApp (Twilio, Mailgun).
- Reescribir `actualizar.php` como cron job con webhooks.
- Eliminar `legacy/` cuando el último módulo migre.

---

## 14.5 Consideraciones específicas del POS

- **Atajos de teclado**: replicar F9/F10/F12/`+`/`−`/`! @ # $ % ^` con
  `react-hotkeys-hook`. Es _crítico_ para la velocidad de los cajeros.
- **Carrito en sesión**: trasladar `$_SESSION['ticket']` a Zustand (en
  memoria) + persistencia opcional en `localStorage` para no perder un
  ticket al refrescar.
- **Impresión térmica**: el navegador moderno maneja `window.print()`
  con `@page { size: 80mm auto }`. Validar con la impresora real (las
  Bixolon/Epson 80 mm son estándar).
- **Lector de código de barras**: el lector USB se comporta como teclado
  → input con `autoFocus` y `onKeyDown` capturando Enter, igual que hoy.
  Para webcam, `html5-qrcode` o `@zxing/browser`.
- **Offline**: el negocio tolera mal estar offline. Considerar SW +
  IndexedDB para que el carrito y el último listado de artículos
  funcionen sin red, y sincronizar cuando vuelva la conexión.
- **Auditoría de pago / vuelto**: replicar exactamente las reglas
  actuales (tolerancia +$10, vuelto > $20 sospechoso, no vuelto sobre
  tarjeta/CC). Idealmente con tests unitarios desde el día uno.
- **Multi-local**: el `id_punto_venta` debe viajar en el JWT (o en la
  sesión de la API) y filtrar todo en server-side, nunca confiar en
  parámetros del front.

---

## 14.6 Buenas prácticas transversales

- **Repositorio Git serio**: PRs, revisión, protección de `main`,
  conventional commits.
- **CI/CD** (GitHub Actions):
  - Lint + tests del front (Vitest + Playwright).
  - Lint + tests del back (PHPUnit/Pest, PHPStan, Psalm).
  - Build del front + deploy por SSH/rsync al hosting.
- **Ambientes**: dev / staging / prod con BD propia cada uno.
- **Backups**: `mysqldump` automático diario + retención.
- **Monitoreo**: Sentry para front y back, logs centralizados.
- **Política de secretos**: `.env` fuera del repo, `.env.example` dentro,
  pre-commit hooks (gitleaks, trufflehog) para evitar otro caso como el
  del token de Mapbox.

---

## 14.7 Checklist resumido para arrancar

- [ ] Crear `.env` y sacar credenciales del repo.
- [ ] Hashear contraseñas y migrar queries críticas a PDO.
- [ ] Decidir backend: Slim 4 (mínimo) vs Laravel 11 (recomendado).
- [ ] Inicializar `server/` con migraciones que reflejen el schema
      actual.
- [ ] Inicializar `apps/pos-web/` con Vite + React + TS + Tailwind.
- [ ] Migrar primero los CRUDs simples (Marcas, Grupos, Proveedores).
- [ ] Mantener WAYS legacy en `/legacy/` hasta el cierre del último módulo.
- [ ] Configurar CI/CD y backups antes de tocar producción.
