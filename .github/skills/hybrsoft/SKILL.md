---
name: hybrsoft-development
description: Hybrsoft project guide for implementation, architecture, patterns and spec-driven development.
---

# Hybrsoft Development Skill

Use this skill at the start of every task in the Hybrsoft repository.

## Responsibilities

| Project | Responsibility |
|---|---|
| `Hybrsoft.EnterpriseManager` | WinUI 3/MSIX app, XAML Views, startup, concrete services and virtual collections |
| `Hybrsoft.UI.Windows` | ViewModels, observable models and UI service contracts |
| `Hybrsoft.FoundationAPI` | ASP.NET Core API, authentication and endpoints |
| `Hybrsoft.Domain` | Shared domain services and interfaces |
| `Hybrsoft.DTOs` | API request and response contracts |
| `Hybrsoft.Enums` | Shared enums and enum extensions |
| `Hybrsoft.Infrastructure` | EF Core, entities, DbContexts and data services |
| `Hybrsoft.Database` | SQL Server SSDT project and deployment scripts |
| `Hybrsoft.AspireAppHost` | Local Aspire orchestration |
| `Hybrsoft.AspireServiceDefaults` | Shared Aspire defaults |

## Required Workflow

1. Read `references/architecture.md`.
2. For data work, read `references/data-patterns.md`.
3. For WinUI work, read `references/winui-patterns.md`.
4. For non-trivial work, read `references/sdd-workflow.md` and use `../../../specs/templates`.
5. Find a similar existing feature before implementing.
6. Change the smallest coherent set of projects.
7. Validate build and behavior.
8. Update SDD artifacts when decisions or task status change.

For menu-backed CRUD features, verify the full registration path: DI, `Startup.ConfigureNavigation()`, `NavigationService.GetTypeViewModelByName()`, `MainShellViewModel` selection routing, and `AuthorizationService` permission checks. See `references/architecture.md` and `references/winui-patterns.md`.

## References

- `references/architecture.md`: project dependencies and startup flow.
- `references/data-patterns.md`: EF Core, SQL Server, CRUD, virtual collections and semantic search.
- `references/winui-patterns.md`: MVVM, XAML, controls, templates, DI and localization.
- `references/sdd-workflow.md`: specification, plan and task conventions.

## Established Reference Implementations

- Use `Student`, `StudentList`, `StudentDetails` and `StudentService` for a standard CRUD flow.
- Use `LostAndFound` for image-based list/grid layouts and hybrid lexical-semantic search.
- Use `*MasterDetailsViewModel` for screens combining lists, details and related collections.
- Use `DataServiceBase` partial files for SQL Server operations.
- Use `GenericListViewModel` and `GenericDetailsViewModel` for shared list and edit behavior.
