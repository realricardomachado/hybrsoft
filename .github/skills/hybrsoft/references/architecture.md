# Hybrsoft Architecture

## Solution Overview

Hybrsoft is a Windows enterprise application composed of a WinUI 3 client, an ASP.NET Core API, Aspire orchestration, EF Core/SQL Server infrastructure and an SSDT database project.

The main solution is `Hybrsoft.slnx`. Managed projects use `.NET 11`.

## Project Dependencies

```text
EnterpriseManager
├── Domain
├── UI.Windows
│   ├── DTOs
│   └── Infrastructure
├── DTOs
└── Infrastructure
    └── Enums

FoundationAPI
├── AspireServiceDefaults
├── Domain
├── DTOs
└── Infrastructure
    └── Enums

AspireAppHost -> FoundationAPI
Database -> SQL Server / SSDT
```

## Desktop Startup

1. `Program.Main` processes app activation and instantiates `App`.
2. `App.OnLaunched` opens the splash screen.
3. `Startup.InitializeCoreAsync` configures dependency injection, settings, navigation and resources.
4. `AppSettings.Current` selects the provider and connection string.
5. The SQL Server connection is tested.
6. `Startup.InitializeDatabaseAsync` loads lookup tables.
7. `MainWindow` is created and initializes the main shell.

Keep startup work in the existing startup and async phases rather than in View constructors.

## Desktop Layers

- **Views**: XAML and minimal code-behind.
- **ViewModels**: state, commands, validation, messages, navigation and async coordination.
- **Services**: adapt EF entities to UI models and orchestrate `IDataService`.
- **VirtualCollections**: load ranges on demand for `DataList` and `DataGrid`.
- **Infrastructure**: common injected services and ViewModel base classes.

## Data Layers

There are two DbContexts:

- `SQLServerDbUniversal`: `Universal` schema.
- `SQLServerDbLearn`: `Learn` schema.

Both inherit `SQLServerDbBase`. `SQLServerDataService` exposes both contexts through partial `DataServiceBase` implementations.

## API

The API uses ASP.NET Core controllers, `[ApiController]`, `api/[controller]` routes and services registered by `FoundationAPI/Extensions/ServiceCollectionExtensions.cs`.

JWT authentication is configured in `FoundationAPI/Program.cs`.

## Aspire

`Hybrsoft.AspireAppHost` registers `Hybrsoft.FoundationAPI` as a .NET project. Changes must verify discovery, ports, HTTPS and service defaults.

## Known Constraints

- No test project is identified in the repository.
- The database project requires SSDT/MSBuild targets that may not exist in a standard `dotnet build` environment.
- The solution uses `net11.0`; verify the SDK before diagnosing build failures.
- Keep credentials in User Secrets or protected settings, never in source files or scripts.
