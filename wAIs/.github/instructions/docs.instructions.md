---
description: >
  Use when updating project documentation, writing an ADR, updating the
  architecture overview, or ticking items in TODO.md after implementing a
  feature. Covers what to update and how.
---

# Documentation Workflow

## After implementing a feature

1. **`docs/TODO.md`** — mark the completed item with `[x]`.
2. **`docs/architecture.md`** — update the diagram or description if the feature changes the system shape (new module, new external dependency, new cross-module event).
3. **ADR** — create a new `docs/decisions/XXXX-<slug>.md` only if a significant technology or design decision was made. Increment the number from the last file in the folder.

## ADR format

```markdown
# ADR-XXXX — <Title>

- **Estado**: Aceptado | Propuesto | Obsoleto | Reemplazado por XXXX
- **Fecha**: YYYY-MM

## Decisión

Short description of what was decided.

## Contexto

Why this decision was needed.

## Consecuencias

Trade-offs, known limitations, what this enables.

## Alternativas descartadas

What else was considered and why it was rejected.
```

## When to write an ADR

| Situation | Write ADR? |
|-----------|-----------|
| New library/framework added to the stack | Yes |
| Significant architectural pattern change | Yes |
| Switching DB schema strategy | Yes |
| Adding a CRUD endpoint | No |
| Changing a component prop | No |

## architecture.md

Update the architecture overview when:
- A new module is added.
- A new external system (AFIP, email, WhatsApp) is integrated.
- The Docker Compose services change.

Keep diagrams as ASCII art or Mermaid — no binary image files.

## Language

All docs are written in **Spanish** (the working language of the project).
Code identifiers, file names, and technical terms stay in English.
