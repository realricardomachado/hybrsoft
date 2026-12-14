# Specification: Cadastro basico de categorias

- Status: Implemented
- Author: GitHub Copilot
- Date: 2026-12-13
- References: Plano aprovado em 2026-12-13

## Context

O sistema ja possui a tabela `Universal.Category` e o cadastro de produtos sera implementado em uma etapa futura. Esta feature adiciona somente a manutencao desktop das categorias.

## Objective

Permitir listar, buscar, criar, visualizar, editar e excluir categorias no WinUI 3, reutilizando os patterns CRUD existentes.

## Out of Scope

- Cadastro de produtos.
- Relacionamento ou integracao de categorias com produtos.
- Endpoints da FoundationAPI.
- Testes automatizados.
- Publicacao/deployment do projeto SQL.
- Busca semantica.

## Actors

- Usuario autorizado do EnterpriseManager.

## Scenarios

### Scenario 1: Criar categoria

**Given** o usuario abre o cadastro de Categorias e inicia um novo registro.

**When** informa um nome valido e uma descricao de ate 1000 caracteres e salva.

**Then** a categoria permanece persistida com ID, datas e termos de busca atualizados.

### Scenario 2: Editar categoria

**Given** uma categoria existente esta aberta em modo de visualizacao.

**When** o usuario altera Name ou Description e salva.

**Then** os dados persistidos sao atualizados e `LastModifiedOn` recebe o horario da alteracao.

### Scenario 3: Buscar categorias

**Given** existem categorias cadastradas.

**When** o usuario informa texto na busca.

**Then** a lista mostra registros cujo `SearchTerms` corresponde ao texto.

### Scenario 4: Excluir categorias

**Given** uma ou mais categorias estao selecionadas.

**When** o usuario confirma a exclusao.

**Then** os registros selecionados sao removidos e a lista e atualizada.

## Functional Requirements

- FR-1: criar categorias.
- FR-2: editar categorias.
- FR-3: excluir categorias individualmente.
- FR-4: excluir categorias em selecao em lote ou por ranges.
- FR-5: listar categorias de forma virtualizada.
- FR-6: buscar categorias por texto.
- FR-7: exibir estados de carregamento, sucesso, aviso e erro.
- FR-8: disponibilizar Categorias no menu Records na posicao `2.7.0`.
- FR-9: exigir a permissao `CategoryReader` para acessar a lista e os detalhes de categorias.

## Non-Functional Requirements

- NFR-1: interface localizada em `pt-BR` e `en-US`.
- NFR-2: operacoes de banco assíncronas.
- NFR-3: limitar o Name a 50 caracteres e Description a 1000 caracteres.
- NFR-4: reutilizar ViewModels, controles, mensageria e logging existentes.

## Business Rules

- BR-1: Name e obrigatorio.
- BR-2: Description e opcional.
- BR-3: registros novos recebem UIDGenerator.Next() e CreatedOn.
- BR-4: create/update atualizam LastModifiedOn e SearchTerms.
- BR-5: exclusao exige confirmacao.
- BR-6: a permissao `SecurityAdministration` tambem pode acessar categorias, conforme a regra de autorizacao administrativa.
- BR-7: `CategoryReader` sera criada pela aplicacao, sem seed no script SQL.
- BR-8: `CategoryID` e do tipo `BIGINT` e deve ser gerado por `UIDGenerator.Next()` antes de montar `SearchTerms`.

## Acceptance Criteria

- AC-1: nome vazio impede o save.
- AC-2: descricao aceita no maximo 1000 caracteres.
- AC-3: create/update persistem Name, Description e timestamps.
- AC-4: busca retorna categorias por Name ou Description.
- AC-5: exclusao individual e em lote funciona apos confirmacao.
- AC-6: o menu aponta para CategoriesViewModel em Records na posicao 2.7.0.
- AC-7: a aplicacao compila nos projetos afetados.
- AC-8: usuarios com `CategoryReader` podem acessar Categorias; usuarios sem `CategoryReader` nem `SecurityAdministration` nao veem o menu nem acessam seus detalhes.
- AC-9: um novo registro recebe `CategoryID` por `UIDGenerator.Next()` antes de `SearchTerms` ser calculado, e o ID e persistido como BIGINT sem IDENTITY.

## Dependencies

- `Universal.Category`.
- GenericListViewModel e GenericDetailsViewModel.
- NavigationItem.Initialize.sql.
- DataRequest, IDataService e DataServiceFactory.

## Risks and Decisions

| Risk or decision | Impact | Treatment |
|---|---|---|
| Tabela original tinha Description NVARCHAR(400) e CategoryID INT IDENTITY | Requer ajuste de schema | Schema alterado; tabela estava vazia e a publicacao foi concluida pelo usuario sem problemas |
| Busca parcial usa wildcard inicial | Indice B-tree nao pode fazer seek por substring | `IX_Category_Name` cobre ordenacao/projecao; nao se considera aceleracao de seek para `LIKE '%term%'` |

## Open Questions

- Nenhuma.

## Validation Outcome

- O usuario confirmou que revisou os arquivos e testou toda a funcionalidade manualmente, com resultado satisfatorio.
- O usuario publicou as alteracoes SQL; a tabela estava vazia e a mudanca de tipo de ID nao causou problemas.
- O usuario confirmou que a permissao `CategoryReader` sera inserida pela aplicacao; nao e necessario seed SQL.
