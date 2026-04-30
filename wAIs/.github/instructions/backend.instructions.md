---
description: >
  Use when creating or modifying backend .NET files: modules, domain entities,
  use cases, repositories, EF migrations, API endpoints, or any C# code under
  backend/. Covers coding style, modular monolith patterns, and feature workflow.
applyTo: "backend/**"
---

# Backend — .NET 10 Coding Conventions

## Style rules (non-negotiable)

- **No `var`** — always use the explicit type: `HttpClient client = factory.CreateClient();`
- **Always use braces**, even for single-line blocks:
  ```csharp
  if (condition)
  {
      DoSomething();
  }
  ```
- **Blank line after every closing brace**, unless the next line is also a closing brace:
  ```csharp
  public void Foo()
  {
      Bar();
  }
                    ← blank line here
  public void Baz() ...
  ```
- **File-scoped namespaces**: `namespace WAIs.Modules.Identity;` (no block)
- **Primary constructors** without `readonly` backing properties whenever possible:
  ```csharp
  public class MyService(IRepository repository)
  {
      public void DoWork() => repository.Save();
  }
  ```
- **No inline comments** unless strictly necessary (architecture gotchas, non-obvious algorithms). Obvious intent, TODOs, and section labels are not comments — they belong in `docs/TODO.md`.
- **XML docs on all public API members** (interfaces, public classes, extension methods, public methods with non-trivial contracts).

## Comments policy

| Situation | Action |
|-----------|--------|
| Temporary work in progress | Track in `docs/TODO.md`, no comment |
| Obvious method body | No comment |
| Public interface / extension method | XML `<summary>` required |
| Non-obvious algorithm or constraint | Inline comment allowed |

## Modular monolith structure

```
src/Modules/<Name>/WAIs.Modules.<Name>/
├── Domain/          ← entities, value objects, domain events
├── Application/     ← use cases (commands/queries via MediatR), validators
├── Infrastructure/  ← EF DbContext + mappings, external integrations
└── Api/             ← IEndpointRouteBuilder extensions
```

### Rules

1. Everything inside a module assembly is `internal` except `<Name>Module` and `<Name>ModuleExtensions`.
2. Modules NEVER reference each other. Cross-module communication uses `IIntegrationEvent` via MediatR.
3. Each module owns its EF schema (prefix or schema name = module name lowercase).
4. The bootstrapper (`WAIs.Api`) is the ONLY project that references all modules.

## Adding a new feature to an existing module

1. **Domain**: add entity/value-object in `Domain/`.
2. **Application**: add `Commands/` or `Queries/` folder; create a MediatR `IRequest<T>` + handler + FluentValidation validator.
3. **Infrastructure**: add EF entity configuration in `Infrastructure/Persistence/`; create and apply migration.
4. **Api**: add endpoint extension method in `Api/`; call it from `<Name>Module.MapEndpoints()`.
5. **Tests**: unit test for the handler (`WAIs.UnitTests`); integration test for the endpoint (`WAIs.IntegrationTests`).
6. **Docs**: update `docs/TODO.md` (tick completed item) and any relevant ADR.

## Adding a new module

1. Create project `src/Modules/<Name>/WAIs.Modules.<Name>/` with Domain / Application / Infrastructure / Api folders.
2. Implement `IModule`, expose `<Name>ModuleExtensions.Add<Name>Module()`.
3. Add project reference in `WAIs.Api.csproj`.
4. Register in `Program.cs`.
5. Add to `WAIs.sln`.
6. Add DB schema name to Postgres notes in `docs/decisions/0003-postgres-ef.md`.

## EF Core conventions

- One `DbContext` per module, named `<Name>DbContext`.
- Migrations live in `Infrastructure/Persistence/Migrations/`.
- Apply migrations automatically in Development; use explicit scripts in production.
- No cross-module foreign keys at the SQL level — use logical IDs only.

## Dependency versions

Managed centrally via `Directory.Packages.props` (CPM). Never add a `Version` attribute to `<PackageReference>` in individual `.csproj` files.
