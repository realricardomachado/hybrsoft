# Hybrsoft Project Instructions

Read `.github/skills/hybrsoft/SKILL.md` before implementation and follow the linked references.

## Essential Rules

- Preserve the project boundaries:
  - `Hybrsoft.EnterpriseManager`: WinUI/MSIX application, XAML views, startup, concrete services and virtual collections.
  - `Hybrsoft.UI.Windows`: ViewModels, observable UI models and UI service contracts.
  - `Hybrsoft.FoundationAPI`: ASP.NET Core API and JWT authentication.
  - `Hybrsoft.Domain`: shared domain services and interfaces.
  - `Hybrsoft.DTOs`: API request and response contracts.
  - `Hybrsoft.Enums`: shared enums and enum extensions.
  - `Hybrsoft.Infrastructure`: EF Core, entities and SQL Server data services.
  - `Hybrsoft.Database`: SQL Server SSDT project and deployment scripts.
- Do not introduce dependencies that point architecture in the wrong direction.
- Locate an existing feature with the same behavior before creating a new abstraction.
- Keep code and documentation in English. Portuguese is allowed only in localized `.resw` values and conversations with the user.
- Use `async/await` for I/O. Preserve existing status, dialog and logging patterns.
- Put user-facing text in `.resw` resources. Do not hard-code new UI text.
- Never commit secrets, connection strings, API keys or certificates.
- Do not edit generated directories such as `.vs`, `bin`, `obj`, `AppPackages` or build output.
- The repository has no identified test project. Add the smallest useful test only when the test infrastructure can be introduced coherently; otherwise document manual validation.
- `.NET 11`, WinUI 3/Windows App SDK and SQL Server are the active platform. The database project may require Visual Studio/SSDT.

## Before Completion

- Run the smallest build or test covering the change.
- For desktop changes, validate navigation, edit mode and status/error behavior.
- For data changes, validate SQL, EF mappings and CRUD behavior.
- Review `git diff` and exclude generated or unrelated files.
