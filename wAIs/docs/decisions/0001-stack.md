# ADR-0001 — Stack global

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Contexto

Reescribir WAYS (PHP procedural + MySQL + Bootstrap/jQuery) con un stack
moderno que el equipo pueda mantener a largo plazo y que minimice deuda
técnica. Hay que decidir lenguaje y plataforma del backend, framework
del frontend y base de datos.

## Decisión

- **Backend**: ASP.NET Core (.NET 10), C# 13, EF Core 10.
- **Frontend**: React 19 + Vite 6 + TypeScript estricto + Material UI v6.
- **Base de datos**: PostgreSQL 16.
- **Orquestación local**: Docker Compose (un único `docker compose up`).

## Consecuencias

**Pros**

- .NET 10 es la última LTS-line con soporte largo, runtime AOT-ready y
  excelente performance.
- React + Vite es estándar de facto para SPAs nuevas; ecosistema enorme.
- TypeScript previene una clase entera de bugs presentes en el legacy.
- MUI cubre todos los componentes que el POS necesita (DataGrid, Dialog,
  formularios) sin tener que armar un design system desde cero.
- Postgres es más capaz que MySQL para consultas analíticas y funciones
  de ventana (estadísticas).

**Contras**

- Curva si el equipo viene exclusivamente de PHP.
- Más complejidad operativa que un único PHP en hosting compartido.
- Más piezas en movimiento (build, contenedores, migraciones).

## Alternativas descartadas

- **Laravel + Vue/Inertia**: válido, pero el equipo prefiere C# y se
  optó por separación clara entre API y SPA.
- **Node.js (NestJS) + React**: Node es viable pero .NET ofrece mejor
  performance para POS multi-local y herramientas EF/Aspire más maduras.
- **Mantener PHP modernizado (Laravel 11)**: opción aceptable como _quick
  win_, pero descartada para la reescritura objetivo.
