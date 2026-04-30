# ADR-0004 — Frontend: React + Vite + MUI

- **Estado**: Aceptado
- **Fecha**: 2026-04

## Decisión

- **React 19** con TypeScript estricto.
- **Vite 6** como bundler y dev server.
- **Material UI v6** (`@mui/material`, `@mui/icons-material`,
  `@mui/x-data-grid`) como sistema de componentes.
- **React Router v7** para ruteo SPA.
- **TanStack Query v5** para cache de red.
- **React Hook Form + Zod** para formularios y validación.

## Por qué Vite y no Next.js

- WAYS es una **SPA detrás de login**: no necesita SSR ni SEO.
- Vite ofrece dev server instantáneo y build mínimo.
- Menos magia, menos lock-in.
- Si en el futuro se necesita SSR, migrar a Next/Remix es factible.

## Por qué MUI y no shadcn/Mantine/Tailwind solo

- MUI trae **todo** lo que un POS necesita (DataGrid, DatePicker, Dialog,
  Snackbar, Form components) con accesibilidad seria.
- Tema único centralizado en `src/theme/`.
- Tipado fuerte en componentes y props.
- shadcn requiere copiar/mantener componentes; Mantine es válido pero el
  equipo prefiere MUI por familiaridad y por DataGrid X.

## Consecuencias

- Bundle inicial mayor que con shadcn/Tailwind (mitigar con
  code-splitting por ruta).
- Hay que respetar el tema (no inventar colores fuera de la paleta).
- DataGrid X tiene plan free y pro; arrancamos con free, evaluar pro
  cuando crezca el módulo de ventas.

## Estructura

```
src/
├── main.tsx              ← bootstrap (ThemeProvider + RouterProvider + QueryClient)
├── App.tsx               ← layout raíz
├── theme/                ← createTheme + tipografía + paleta
├── routes/               ← definición de rutas y guards
├── shared/
│   ├── api/              ← fetch wrapper, instancia de Query, tipos
│   ├── hooks/
│   └── components/
└── features/
    ├── auth/
    ├── catalog/
    ├── sales/
    └── ...
```

Cada feature contiene sus propios componentes, hooks, servicios y tests.
