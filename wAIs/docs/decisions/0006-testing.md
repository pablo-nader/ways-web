# ADR-0006 — Estrategia de testing

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Pirámide

```
         /\
        /e2e\        ← pocos, lentos, end-to-end (Playwright)
       /----\
      / int. \       ← integración API + DB real (Testcontainers)
     /--------\
    /  unit    \     ← muchos, rápidos, puros (xUnit, Vitest)
   /------------\
```

## Backend (.NET)

- **xUnit** como runner.
- **FluentAssertions** para aserciones legibles.
- **NSubstitute** para mocks (preferido sobre Moq por API más fluida).
- **Testcontainers for .NET** (`Testcontainers.PostgreSql`) para los
  tests de integración: cada suite levanta un Postgres efímero.
- **WebApplicationFactory** para tests de API end-to-end in-process.
- Estructura:
  ```
  tests/
  ├── WAIs.UnitTests/           ← lógica de dominio y use cases
  └── WAIs.IntegrationTests/    ← API + EF + Postgres real
  ```

## Frontend (React)

- **Vitest** como runner (compatible con Vite, rapidísimo).
- **@testing-library/react** + `@testing-library/user-event`.
- **jsdom** como entorno.
- **MSW** (Mock Service Worker) para mockear la API en unit tests.
- Estructura: tests **co-ubicados** con el código (`*.test.tsx`)
  o en `tests/`.

## End-to-end

- **Playwright** ejecutado contra `web` levantado con la stack real
  (Compose).
- En CI: levantar la stack, esperar healthchecks, correr Playwright,
  publicar `playwright-report/`.

## CI

GitHub Actions con jobs paralelos:

1. `lint`: dotnet format + ESLint + Prettier check.
2. `unit-backend`: `dotnet test --filter Category=Unit`.
3. `integration-backend`: `dotnet test --filter Category=Integration`
   (usa Testcontainers).
4. `unit-frontend`: `pnpm test --coverage`.
5. `e2e`: `docker compose up -d` → `pnpm test:e2e` → `docker compose down`.
6. `build-images`: `docker buildx build` para cachear capas.

## Cobertura objetivo (no estricto)

- Use cases (Application layer): **>80 %**.
- Componentes UI clave (forms, tablas): **>70 %**.
- Resto: best-effort.
