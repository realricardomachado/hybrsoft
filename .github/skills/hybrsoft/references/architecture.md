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

## Desktop Navigation and Authorization

Navigation is configured across a few coordinated points:

- Register every ViewModel/View pair in `Startup.ConfigureNavigation()`.
- Register feature services and ViewModels in `ServiceLocator`.
- `NavigationService.GetTypeViewModelByName()` resolves the string stored in `NavigationItem.ViewModel`. Add every new menu ViewModel to this switch; an unknown name throws and can prevent the menu tree from loading.
- `MainShellViewModel` routes menu selections by ViewModel name. List pages that need state should receive their list args here.

Authorization must reflect the menu's responsibility:

- `AuthorizationService.CanAccessViewModel()` groups each feature's list and detail ViewModels and checks its reader permission, normally allowing `SecurityAdministration` as an override.
- The final administrative fallback is for entries under the Administration menu (level `99.0.0`) and explicitly administrative features such as App Logs. Do not put ordinary Records features there.
- Add accessible list ViewModels to `GetDefaultAccessibleViewModel()` so initial navigation follows the same permission checks.
- Add the permission name to `Hybrsoft.Enums.Permissions`. Create/seed the matching `Universal.Permission` record according to the product's permission-management and deployment workflow; do not assume every permission belongs in an initialization script.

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
