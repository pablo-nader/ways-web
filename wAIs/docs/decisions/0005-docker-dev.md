# ADR-0005 — Todo en Docker (incluyendo desarrollo)

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Decisión

Toda la stack —`db`, `api`, `web`— se levanta con un solo comando:

```powershell
docker compose up --build
```

- `docker-compose.yml` define la versión "production-like".
- `docker-compose.override.yml` (auto-aplicado en dev) sobrescribe `api`
  y `web` para usar **bind mounts** + `dotnet watch` / `vite dev` con HMR.
- Los `node_modules` y los paquetes NuGet viven en **volúmenes nombrados**
  para no degradar performance en Windows/macOS.

## Beneficios

- Onboarding nuevo dev = clonar repo + `docker compose up`.
- Mismo Postgres en todos los entornos (sin "en mi máquina anda").
- Variables sensibles aisladas en `.env` (no se commitean).
- Healthchecks aseguran que la API espera a Postgres antes de arrancar.

## Trade-offs

- En Windows/macOS, los bind mounts con `node_modules` crudos son
  lentos: por eso se usan **named volumes** sobre `/app/node_modules` y
  `~/.nuget/packages`.
- `dotnet watch` puede no detectar cambios sin
  `DOTNET_USE_POLLING_FILE_WATCHER=1` (queda configurado).
- Hay que reconstruir imágenes cuando cambian los `Dockerfile`s o los
  paquetes globales (`docker compose build api`).

## Producción

- Las imágenes _dev_ no se publican.
- Para producción se construyen las imágenes definidas en
  `Dockerfile` (multi-stage, sin SDK, optimizadas).
- El front se sirve estático con Nginx; el back corre Kestrel detrás de
  un reverse proxy.
