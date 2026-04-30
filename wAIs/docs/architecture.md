# Arquitectura — wAIs

> Documento de alto nivel. Para decisiones específicas, ver
> [`decisions/`](./decisions/) (ADRs).

## Contexto

`wAIs` es la reescritura moderna del POS WAYS (procedural PHP, ver
`legacy/`). El objetivo es ofrecer la misma funcionalidad de negocio con
un stack mantenible, testeable y desplegable de forma reproducible.

## Vista de despliegue

```
┌──────────────────────────────────────────────────────────────┐
│                       Docker Compose                         │
│                                                              │
│   ┌─────────────┐    ┌──────────────────┐    ┌────────────┐  │
│   │   web       │    │       api        │    │     db     │  │
│   │ Vite + MUI  │───▶│  ASP.NET Core    │───▶│ Postgres16 │  │
│   │ React 19    │    │  .NET 10         │    │            │  │
│   │             │    │  Modular Mono.   │    │            │  │
│   │ :5173       │    │  :5080           │    │ :5432      │  │
│   └─────────────┘    └──────────────────┘    └────────────┘  │
└──────────────────────────────────────────────────────────────┘
```

- **Un solo proceso** para la API: monolito modular. Los módulos viven
  en un mismo deployable pero están **aislados por contrato** (referencias
  unidireccionales y comunicación interna por interfaces / eventos).
- **Una sola SPA** para el front, servida estáticamente en producción
  (Nginx) y con `vite dev` + HMR en desarrollo.
- **Una sola base** Postgres compartida por la API. Cada módulo posee su
  **schema** (`identity`, `catalog`, `sales`, …); ninguno toca tablas de
  otro módulo directamente.

## Backend — Modular Monolith

Inspirado en _"Modular Monolith"_ (Kamil Grzybek) y _Clean Architecture_,
pero pragmático.

### Layout

```
backend/
├── WAIs.sln
├── src/
│   ├── Bootstrapper/
│   │   └── WAIs.Api/                 ← composition root (Program.cs, DI)
│   ├── Shared/
│   │   ├── WAIs.Shared.Abstractions/ ← interfaces, base types, contratos
│   │   └── WAIs.Shared.Infrastructure/ ← EF base, módulos infra común
│   └── Modules/
│       ├── Identity/  WAIs.Modules.Identity
│       ├── Catalog/   WAIs.Modules.Catalog
│       └── Sales/     WAIs.Modules.Sales
└── tests/
    ├── WAIs.UnitTests/
    └── WAIs.IntegrationTests/
```

### Reglas

1. **Bootstrapper** (`WAIs.Api`) es el único proyecto que **referencia**
   a todos los módulos. Los módulos nunca se referencian entre sí.
2. Cada módulo expone **una y solo una** clase pública:
   `XxxModuleExtensions` con `AddXxxModule(IServiceCollection, IConfiguration)`
   y `MapXxxModule(IEndpointRouteBuilder)`. Todo lo demás es `internal`.
3. Cada módulo tiene su **schema** Postgres y su **`DbContext`** propios.
4. Comunicación entre módulos: **eventos** vía `MediatR` (in-process por
   ahora; preparado para mover a un bus en el futuro).
5. Un módulo puede **publicar** `IntegrationEvent`s (en `Shared.Abstractions`)
   y otro **suscribirse**. Sin acoplamiento a tipos internos.

### Internamente cada módulo se organiza así

```
WAIs.Modules.<Nombre>/
├── Domain/         ← entidades, value objects, eventos de dominio
├── Application/    ← use cases (CQRS), validators, DTOs
├── Infrastructure/ ← DbContext, migraciones, repos, integraciones
├── Api/            ← endpoints HTTP (Minimal APIs)
└── <Nombre>ModuleExtensions.cs
```

### Decisiones técnicas resumidas

| Tema             | Elección                                                           |
| ---------------- | ------------------------------------------------------------------ |
| Framework        | ASP.NET Core 10, Minimal APIs.                                     |
| ORM              | EF Core 10 + Npgsql.                                                |
| Mediator / CQRS  | MediatR.                                                            |
| Validación       | FluentValidation.                                                   |
| Mapeo            | Mapperly (source generator) o manual (sin AutoMapper).             |
| Auth             | JWT + ASP.NET Identity (en módulo `Identity`) — fase posterior.    |
| Logging          | `Microsoft.Extensions.Logging` + Serilog sink (estructurado).      |
| Observabilidad   | OpenTelemetry (preparado, sin exporter activo en dev).             |
| Testing          | xUnit + FluentAssertions + NSubstitute + Testcontainers.           |

## Frontend — React + Vite + MUI

### Layout

```
frontend/
├── package.json
├── vite.config.ts
├── tsconfig.json
├── index.html
├── src/
│   ├── main.tsx
│   ├── App.tsx
│   ├── theme/         ← tema MUI (paleta, tipografía)
│   ├── routes/        ← React Router v7
│   ├── shared/        ← api client, hooks, utils
│   └── features/      ← un folder por feature (vacío por ahora)
├── tests/             ← Vitest + Testing Library
└── e2e/               ← Playwright
```

### Decisiones técnicas

| Tema              | Elección                                                          |
| ----------------- | ----------------------------------------------------------------- |
| Bundler           | Vite 6.                                                            |
| Lenguaje          | TypeScript estricto.                                               |
| UI                | Material UI (`@mui/material`) v6 + `@mui/icons-material`.          |
| Router            | React Router v7.                                                   |
| Cache de red      | TanStack Query v5.                                                 |
| Estado local      | Zustand (cuando haga falta — empezamos sin él).                   |
| Forms             | React Hook Form + Zod.                                             |
| Tests unitarios   | Vitest + Testing Library + jsdom.                                  |
| Tests e2e         | Playwright.                                                         |
| Lint / formato    | ESLint 9 (flat config) + Prettier.                                 |

## Observabilidad y operación

- Logs estructurados (Serilog en API, `console` en web).
- Healthchecks: `db` y `api` exponen healthcheck para Compose y futuros
  orchestradores.
- Migraciones: cada módulo tiene su propia secuencia EF; al iniciar la
  API, en `Development`, se aplican automáticamente.

## Decisiones registradas

- [ADR-0001](./decisions/0001-stack.md) — Stack global.
- [ADR-0002](./decisions/0002-modular-monolith.md) — Modular monolith en .NET.
- [ADR-0003](./decisions/0003-postgres-ef.md) — Postgres + EF Core.
- [ADR-0004](./decisions/0004-frontend-mui.md) — React + Vite + MUI.
- [ADR-0005](./decisions/0005-docker-dev.md) — Todo en Docker (incluyendo dev).
- [ADR-0006](./decisions/0006-testing.md) — Estrategia de testing.
