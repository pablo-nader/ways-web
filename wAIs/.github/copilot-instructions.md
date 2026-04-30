# WAIs — Project Guidelines

## Overview

Full-stack POS system. Monorepo with two applications:

- `backend/` — .NET 10 modular monolith (ASP.NET Core Minimal API)
- `frontend/` — React 19 + Vite 6 + TypeScript (strict) + Material UI v6

Architecture decisions: [`docs/decisions/`](docs/decisions/)
Feature backlog: [`docs/TODO.md`](docs/TODO.md)
Architecture overview: [`docs/architecture.md`](docs/architecture.md)

## Conventions

See the per-stack instruction files:

- Backend patterns and coding rules → `.github/instructions/backend.instructions.md`
- Frontend patterns and coding rules → `.github/instructions/frontend.instructions.md`
- Testing patterns (unit, integration, e2e) → `.github/instructions/testing.instructions.md`
- Docs and ADR update workflow → `.github/instructions/docs.instructions.md`

## Build & Run

```powershell
cp .env.example .env
docker compose up --build
```

| Service | URL |
|---------|-----|
| API | http://localhost:5080 (Swagger: /swagger) |
| Web | http://localhost:5173 |
| DB  | localhost:5432 |

## Tests

```bash
# Backend
dotnet test backend/WAIs.sln

# Frontend unit
pnpm --prefix frontend test

# e2e
pnpm --prefix frontend test:e2e
```
