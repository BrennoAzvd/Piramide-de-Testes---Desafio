# Pirâmide de Testes: ToDoApp

Desafio de testes de software em C#. O domínio é pequeno (projetos com tarefas) e o foco está nos testes, escritos nos quatro níveis da pirâmide: unitário, integração, sistema e aceitação.

## Regras de negócio

- Todo projeto tem nome. Sem nome, é lançado erro.
- Toda tarefa tem título, descrição, prioridade (baixa, média ou alta) e data de vencimento.
- Um projeto aceita no máximo 2 tarefas de prioridade alta.
- Uma tarefa vencida não pode ser concluída.
- Um projeto sem tarefas é inválido.

## Testes

São 14 testes automatizados com xUnit e 3 cenários de aceitação em Gherkin (SpecFlow).

| Nível | Projeto | Testes | O que cobre |
| :-- | :-- | :-- | :-- |
| Unitário | `tests/ToDoApp.UnitTests` | 9 | Entidades `Projeto` e `Tarefa` e os casos de uso |
| Integração | `tests/ToDoApp.IntegrationTests` | 3 | Projeto e tarefas trabalhando juntos, incluindo o limite de prioridade alta e a remoção de tarefas |
| Sistema | `tests/ToDoApp.SystemTests` | 2 | Fluxo completo: criar projeto, adicionar tarefa e concluí-la |
| Aceitação | `tests/ToDoApp.AcceptanceTests` | 3 cenários | BDD com SpecFlow, escrito em português (`Features/ProjetoTarefa.feature`) |

Exemplo de cenário:

```gherkin
Cenário: Não deve permitir mais de duas tarefas de alta prioridade
  Dado que eu tenha um projeto com duas tarefas de alta prioridade
  Quando eu tentar adicionar uma terceira tarefa de alta prioridade
  Então deve ser exibido um erro
```

## Estrutura

```
src/
  ToDoApp.Core            entidades (Projeto, Tarefa)
  ToDoApp.Application     casos de uso (CriarProjeto, AdicionarTarefa, ConcluirTarefa)
  ToDoApp.Infrastructure  ainda vazio
  ToDoApp.ConsoleApp      ainda vazio (Hello World)
tests/
  ToDoApp.UnitTests
  ToDoApp.IntegrationTests
  ToDoApp.SystemTests
  ToDoApp.AcceptanceTests
```

As camadas `Infrastructure` e `ConsoleApp` não têm código de verdade. O desafio era sobre os testes.

## Como rodar

Precisa do [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test ToDoApp.sln
```

## Tecnologias

C#, .NET 9, xUnit, SpecFlow.
