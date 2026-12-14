# Technical Plan: cadastro basico de categorias

- Spec: `spec.md`
- Status: Complete

## Proposed Solution

Adicionar CRUD completo para `Category` em Infrastructure, UI.Windows e EnterpriseManager, seguindo Permission/Role como referencia visual e funcional.

## Affected Files and Projects

| Area/project | Change |
|---|---|
| Hybrsoft.Database | Ajustar Category.sql e inserir item Categorias no NavigationItem.Initialize.sql |
| Hybrsoft.Infrastructure | CRUD, consulta, contagem e keys de Category |
| Hybrsoft.UI.Windows | CategoryModel, ICategoryService, args e ViewModels |
| Hybrsoft.EnterpriseManager | adapter, virtual collection, views, DI, navegacao e .resw |

## Expected Flow

EnterpriseManager -> CategoryService -> IDataServiceFactory -> DataServiceBase -> SQLServerDbUniversal -> `Universal.Category`.

## Data and Migration

- `Category.CategoryID`: BIGINT, gerado pela aplicacao com `UIDGenerator.Next()` (sem IDENTITY).
- `Category.Name`: NVARCHAR(50), obrigatorio.
- `Category.Description`: NVARCHAR(1000), opcional.
- Indice `IX_Category_Name` sobre `Name`, incluindo `SearchTerms` e `Description` para cobrir ordenacao/projecao sem colocar a coluna longa de busca na chave.
- `CreatedOn`, `LastModifiedOn` e `SearchTerms` atualizados no data service.
- `CategoryReader` protege lista e detalhes; `SecurityAdministration` continua com acesso administrativo.
- A permissao `CategoryReader` sera inserida pela aplicacao; nao sera criada por script SQL.
- Sem tabela nova, chave estrangeira ou migration nova.

## UX and Localization

- DataList com colunas ID, Name e Description.
- Details com Name e FormDescriptionBox.
- Card compacto com ID e metadados.
- Recursos em pt-BR e en-US.

## API

- Nenhuma alteracao.

## Alternatives Considered

| Alternative | Rejection reason |
|---|---|
| Integrar categorias a produtos agora | Cadastro de produtos sera planejado separadamente |
| Implementar API agora | Escopo confirmado somente para WinUI 3 |
| Criar layout grid | Categoria nao possui imagem/dado visual central |

## Validation

- build: `dotnet build Hybrsoft.EnterpriseManager\Hybrsoft.EnterpriseManager.csproj --no-restore -p:Platform=x64` concluido com sucesso, 0 erros.
- tests: nao aplicavel nesta etapa.
- manual validation: usuario confirmou revisao dos arquivos e teste manual completo com sucesso.
- data validation: usuario publicou os scripts SQL sem problemas; a tabela estava vazia durante a mudanca de `INT IDENTITY` para `BIGINT`.

## Risks

- A busca `LIKE '%term%'` nao pode fazer seek em indice B-tree por SearchTerms; o indice existente e para cobertura da projecao e ordenacao por Name.
