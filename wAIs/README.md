# wAIs

Reescritura moderna del sistema **WAYS** (ver [`legacy/`](../legacy/) y [`docs/`](../docs/)).

Dos aplicaciones que corren juntas vía Docker Compose:

| Servicio   | Tecnología                                            | Puerto local |
| ---------- | ------------------------------------------------------ | ------------ |
| `db`       | PostgreSQL 16                                          | `5432`       |
| `api`      | ASP.NET Core (.NET 10) — modular monolith + EF Core    | `5080`       |
| `web`      | React 19 + Vite 6 + TypeScript + Material UI v6        | `5173`       |

> En esta etapa **no hay lógica de negocio**: solo el esqueleto de cada
> aplicación, listo para agregar módulos. Ver [docs/TODO.md](./docs/TODO.md)
> para el plan de features.

## Requisitos

- Docker Desktop (con Compose v2).
- Opcional para desarrollo nativo:
  - .NET SDK **10.0** ([dotnet.microsoft.com](https://dotnet.microsoft.com/download)).
  - Node.js **20+** y `pnpm` (o `npm`).

## Levantar todo

```powershell
cd wAIs
copy .env.example .env
docker compose up --build
```

- Web: <http://localhost:5173>
- API: <http://localhost:5080> (Swagger en `/swagger`)
- Postgres: `localhost:5432` (usuario/clave en `.env`).

## Estructura

```
wAIs/
├── docker-compose.yml          ← orquesta db + api + web
├── docker-compose.override.yml ← overrides dev (hot reload, volumes)
├── .env.example                ← template de variables
├── docs/                       ← decisiones de arquitectura + TODO
│   ├── architecture.md
│   ├── TODO.md
│   └── decisions/              ← ADRs (Architecture Decision Records)
├── backend/                    ← API .NET 10 (modular monolith)
│   ├── WAIs.sln
│   ├── src/
│   │   ├── Bootstrapper/WAIs.Api/      ← composition root
│   │   ├── Shared/                     ← kernel + infra compartida
│   │   └── Modules/                    ← Identity, Catalog, Sales…
│   └── tests/                          ← unit + integration
└── frontend/                   ← React + Vite + TS + MUI
    ├── src/
    ├── tests/                  ← Vitest (unit)
    └── e2e/                    ← Playwright (e2e)
```

## Tests

```powershell
# Backend
docker compose run --rm api dotnet test

# Frontend (unit)
docker compose run --rm web pnpm test

# Frontend (e2e)
docker compose run --rm web pnpm test:e2e
```

## Documentación

- [docs/architecture.md](./docs/architecture.md) — visión general.
- [docs/decisions/](./docs/decisions/) — ADRs con cada decisión.
- [docs/TODO.md](./docs/TODO.md) — features sugeridas en orden.
