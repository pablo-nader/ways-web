# ADR-0003 — Postgres + EF Core

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Decisión

- **PostgreSQL 16** como motor único.
- **EF Core 10** con el provider `Npgsql.EntityFrameworkCore.PostgreSQL`.
- Cada módulo tiene su propio `DbContext` y su propio **schema** (p. ej.
  `identity`, `catalog`, `sales`).
- Migraciones por módulo (`dotnet ef migrations add ... --context XxxDbContext`).
- En `Development` se aplican automáticamente al iniciar la API; en
  `Production` se aplican explícitamente desde un job de despliegue.

## Por qué Postgres y no MySQL

- `JSONB` y operadores enriquecidos para datos semi-estructurados.
- Funciones de ventana, CTEs y `MATERIALIZED VIEW` para los reportes.
- Tipos nativos (`uuid`, `numeric`, `interval`, `timestamptz`).
- Transacciones DDL (las migraciones son atómicas).
- Mejor ecosistema de tooling (pgAdmin, Datagrip, `psql`).
- Hosting accesible (Supabase, Neon, RDS, Aiven, propio en VPS).

## Por qué EF Core y no Dapper / micro-ORM

- Productividad muy alta para los CRUDs (la mayoría del sistema).
- Migraciones automáticas y versionadas.
- Tracking, navegaciones, change-tracking — útil para los agregados de
  ventas (Sale + SaleItems).
- Para queries de reporte se puede caer a SQL crudo / `FromSqlRaw` o
  vistas; no es excluyente con Dapper si en algún hot-path hace falta.

## Consecuencias

- Hay que cuidar los _N+1_ y proyectar a DTOs (no devolver entidades).
- Cada módulo es responsable de mantener sus migraciones limpias.
- Schemas separados implican que **no se permiten foreign keys
  cross-module** a nivel SQL: las relaciones se resuelven por _ID_ y se
  validan en el dominio.
