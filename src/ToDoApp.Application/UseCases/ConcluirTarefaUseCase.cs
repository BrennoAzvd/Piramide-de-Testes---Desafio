using ToDoApp.Core.Entities;

namespace ToDoApp.Application.UseCases;

public class ConcluirTarefaUseCase
{
    public void Executar(Tarefa tarefa)
    {
        if (tarefa == null) throw new ArgumentNullException(nameof(tarefa));
        tarefa.Concluir();
    }
}
