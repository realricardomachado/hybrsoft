# Tasks: cadastro basico de categorias

- Spec: `spec.md`
- Plan: `plan.md`

## Implementation

- [x] Task 1: atualizar scripts SQL de Category e NavigationItem
  - Result: Category aceita Description NVARCHAR(1000) e o menu Categorias existe em Records 2.7.0 com icone 0xE8EC. `CategoryReader` sera criada pela aplicacao.
  - Files: `Category.sql`, `NavigationItem.Initialize.sql`
  - Dependency: nenhuma
  - Validation: revisar DDL e bloco SQL.

- [x] Task 2: implementar CRUD de Category no Infrastructure
  - Result: get, ranges, keys, count, update e delete estao no IDataService/DataServiceBase.
  - Files: `IDataService.cs`, `DataServiceBase.Categories.cs`
  - Dependency: Task 1
  - Validation: build dos projetos afetados.

- [x] Task 3: implementar modelo, service e ViewModels de Category
  - Result: feature CRUD disponivel para a UI desktop.
  - Files: UI.Windows model/service/args/ViewModels
  - Dependency: Task 2
  - Validation: build e compilacao XAML.

- [x] Task 4: implementar telas, DI e navegacao
  - Result: list/detail/card e registro de ViewModels/rotas.
  - Files: EnterpriseManager views/services/configuration
  - Dependency: Task 3
  - Validation: build e navegacao manual.

- [x] Task 5: localizar textos da feature
  - Result: UI, erros, confirmações e mensagens em pt-BR/en-US.
  - Files: `.resw` do EnterpriseManager
  - Dependency: Task 4
  - Validation: revisar recursos.

## Final Validation

- [x] AC-1 through AC-9 reviewed
- [x] Build executed
- [x] Manual behavior validated
- [x] Scripts/migrations validated
- [x] Localization reviewed
- [x] `git diff` reviewed

## Evidence

| Item | Result/command |
|---|---|
| Build x64 | `dotnet build ... -p:Platform=x64 --no-restore` — sucesso, 0 erros |
| XML resources | Todos os `.resw` analisados como XML válido |
| SQL | `Description NVARCHAR(1000)`, `SearchTerms NVARCHAR(1200)`, indice `IX_Category_Name`, menu `2.7.0` com `0xE8EC` |
| Category ID | `UIDGenerator.Next()` atribuido antes de calcular `SearchTerms`; coluna BIGINT sem IDENTITY |
| Manual | Usuario revisou e testou toda a funcionalidade; confirmou operacao satisfatoria |
| SQL publication | Usuario publicou os scripts; tabela vazia, sem problemas na mudanca para BIGINT sem IDENTITY |
