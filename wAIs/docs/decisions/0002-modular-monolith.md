# ADR-0002 — Modular monolith en .NET

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Contexto

WAYS es un sistema de tamaño medio con dominios bien identificables
(identidad, catálogo, ventas, stock, caja, reportes). Hay que elegir
entre microservicios y monolito.

## Decisión

Monolito **modular**: una sola aplicación deployable
(`WAIs.Api`) que compone N módulos independientes. Cada módulo:

- Vive en un proyecto C# propio (`WAIs.Modules.<Nombre>`).
- Tiene su propio **schema** Postgres y su propio `DbContext`.
- Solo expone una clase pública: `XxxModuleExtensions` con
  `AddXxxModule(...)` y `MapXxxModule(...)`. Todo lo demás es `internal`.
- No referencia a otros módulos. Comunicación entre módulos vía
  contratos en `WAIs.Shared.Abstractions` y eventos `MediatR`.

## Consecuencias

**Pros**

- Deployment simple (un contenedor) sin perder modularidad lógica.
- Refactor barato dentro de un módulo (todo es `internal`).
- Si en el futuro hace falta extraer un módulo a microservicio, ya está
  aislado.
- Menos costo operativo (no hay red, service discovery, etc.).

**Contras**

- Hay que disciplinarse para no compartir tipos entre módulos.
- Una falla del proceso afecta a todos los módulos.

## Alternativas descartadas

- **Microservicios desde el día 1**: sobre-ingeniería para la escala
  actual, costo operativo alto.
- **Monolito tradicional sin modularización**: regresaríamos al problema
  del legacy (todo acoplado).
- **Vertical Slice puro sin módulos físicos**: válido a nivel de carpeta,
  pero los proyectos físicos refuerzan los límites con el compilador.

## Referencias

- Kamil Grzybek — _Modular Monolith Primer_.
- Microsoft — _Microservices in .NET — but start with a Modular Monolith_.
