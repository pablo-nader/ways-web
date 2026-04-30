---
description: >
  Use when creating or modifying frontend React/TypeScript files: components,
  hooks, routes, features, API calls, state management, styles, or any file
  under frontend/src/. Covers coding style, feature structure, and workflow.
applyTo: "frontend/**"
---

# Frontend — React 19 + Vite 6 + TypeScript Conventions

## Style rules (non-negotiable)

- **TypeScript strict mode** — no `any`, no `@ts-ignore` without explanation.
- **No inline comments** unless strictly necessary. JSDoc on exported functions and hooks.
- **JSDoc on all exported functions and hooks**:
  ```ts
  /** Returns the current authenticated user, or null if unauthenticated. */
  export function useCurrentUser(): User | null { ... }
  ```
- Named exports everywhere; default exports only for route-level components (React Router convention).
- Barrel files (`index.ts`) only at the feature boundary, not inside subfolders.

## Feature structure

```
src/features/<name>/
├── components/      ← UI components, co-located *.test.tsx
├── hooks/           ← useXxx hooks
├── api/             ← TanStack Query keys + fetcher functions
├── types.ts         ← feature-local types/zod schemas
└── index.ts         ← public surface (re-exports used by routes)
```

Features NEVER import from each other's internal folders. Cross-feature data flows through shared state or URL params.

## Adding a new feature

1. Create `src/features/<name>/` with the folders above.
2. Add fetcher functions in `api/` using `apiFetch` from `shared/api/client.ts`.
3. Add TanStack Query hooks in `hooks/` (`useQuery` / `useMutation`).
4. Build components in `components/`; use MUI components and the project theme.
5. Add form pages using React Hook Form + Zod.
6. Register route(s) in `src/routes/index.tsx`.
7. Add unit tests co-located with components; add an e2e smoke test if the feature has a critical happy path.
8. Update `docs/TODO.md`.

## Adding a new route

1. Define the page component in `src/features/<name>/components/<Name>Page.tsx`.
2. Add the route to `src/routes/index.tsx` under the appropriate parent.
3. If the route requires auth, wrap it with the auth guard (once implemented).

## MUI conventions

- Use MUI components from `@mui/material/*` (tree-shakable imports).
- Custom styles via `sx` prop or `styled()` — no external CSS unless unavoidable.
- Theme customisation goes in `src/theme/index.ts` only.
- Use `@mui/x-data-grid` for all tabular data.

## State and data fetching

- Server state → TanStack Query (`useQuery`, `useMutation`, `useInfiniteQuery`).
- Form state → React Hook Form + Zod resolver.
- Global UI state (drawer open, selected location) → React context or Zustand (add when needed).
- Do NOT use `useEffect` to fetch data; use TanStack Query.

## API client

`src/shared/api/client.ts` exports `apiFetch<T>`. Base URL from `import.meta.env.VITE_API_URL`.
When the backend generates an OpenAPI spec, replace with the generated client and remove `apiFetch`.

## Environment variables

All frontend env vars must be prefixed with `VITE_` and declared in `src/vite-env.d.ts`.
