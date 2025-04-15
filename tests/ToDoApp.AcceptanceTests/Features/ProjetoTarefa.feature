Funcionalidade: Gerenciamento de Tarefas em Projetos
  Para organizar melhor meu trabalho
  Como usuário da aplicação
  Eu quero adicionar tarefas a projetos e concluir tarefas

  Cenário: Adicionar uma tarefa válida ao projeto
    Dado que eu tenha um novo projeto
    Quando eu adicionar uma tarefa válida
    Então o projeto deve conter 1 tarefa

  Cenário: Concluir uma tarefa dentro do prazo
    Dado que eu tenha uma tarefa válida
    Quando eu concluir a tarefa
    Então a tarefa deve estar marcada como concluída

  Cenário: Não deve permitir mais de duas tarefas de alta prioridade
    Dado que eu tenha um projeto com duas tarefas de alta prioridade
    Quando eu tentar adicionar uma terceira tarefa de alta prioridade
    Então deve ser exibido um erro
