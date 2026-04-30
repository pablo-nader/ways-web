---
description: >
  Use when writing, running, or debugging tests of any kind: unit tests,
  integration tests, or e2e tests for the backend or frontend. Covers
  test structure, naming, tooling, and how to add tests for new features.
---

# Testing Strategy

See the full rationale in [`docs/decisions/0006-testing.md`](../../docs/decisions/0006-testing.md).

## Backend — Unit tests (`WAIs.UnitTests`)

**Stack**: xUnit + FluentAssertions + NSubstitute

- One test class per production class, in the same namespace.
- Test method naming: `<Method>_<Scenario>_<ExpectedResult>` (snake_case words).
- Use `NSubstitute.Substitute.For<T>()` to mock dependencies; never mock the system under test.
- Arrange / Act / Assert with a blank line separating each section.

```csharp
[Fact]
public async Task Handle_ValidCommand_ReturnsCreatedId()
{
    IProductRepository repository = Substitute.For<IProductRepository>();
    CreateProductHandler sut = new(repository);
    CreateProductCommand command = new("Widget", 10.00m);

    ProductId result = await sut.Handle(command, CancellationToken.None);

    result.Should().NotBeEmpty();
}
```

## Backend — Integration tests (`WAIs.IntegrationTests`)

**Stack**: `WebApplicationFactory<Program>` + Testcontainers.PostgreSql

- Each test class inherits from a shared `IntegrationTestBase` (to be created) that starts a Postgres container and creates a `WebApplicationFactory` pointing at it.
- Use `HttpClient` from `factory.CreateClient()`.
- Reset DB state between tests using transactions or `TRUNCATE`.
- Tag with `[Trait("Category", "Integration")]` so CI can filter.

## Frontend — Unit tests

**Stack**: Vitest + @testing-library/react + jsdom

- Co-locate test files: `Button.test.tsx` next to `Button.tsx`.
- Use `render` + `screen` + `userEvent` from Testing Library.
- Mock API calls with MSW (`src/mocks/`); never hit the real API in unit tests.
- Prefer queries that reflect user perspective: `getByRole`, `getByLabelText`, `getByText`.

```tsx
it('shows error when field is empty', async () => {
  render(<LoginForm />);
  await userEvent.click(screen.getByRole('button', { name: /ingresar/i }));
  expect(screen.getByText(/requerido/i)).toBeInTheDocument();
});
```

## Frontend — e2e (Playwright)

- Tests live in `e2e/tests/`.
- Config in `e2e/playwright.config.ts`; base URL from `E2E_BASE_URL` env var.
- Each e2e test covers one critical user journey.
- Use `page.getByRole` / `page.getByLabel` — avoid CSS selectors.
- Run against the full Docker Compose stack: `docker compose up -d` first.

## Adding tests for a new backend feature

1. Add unit test for the handler in `WAIs.UnitTests/<Module>/`.
2. Add integration test for the endpoint in `WAIs.IntegrationTests/<Module>/`.
3. Run `dotnet test backend/WAIs.sln` before committing.

## Adding tests for a new frontend feature

1. Add unit tests co-located with each non-trivial component.
2. Add an MSW handler in `src/mocks/handlers.ts` for the feature's API endpoints.
3. Add an e2e smoke test in `e2e/tests/<feature>.spec.ts` for the happy path.
4. Run `pnpm --prefix frontend test` and `pnpm --prefix frontend test:e2e` before committing.
