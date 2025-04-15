using ToDoApp.Core.Entities;

namespace ToDoApp.Application.UseCases;

public class AdicionarTarefaUseCase
{
    public void Executar(Projeto projeto, Tarefa tarefa)
    {
        if (projeto == null) throw new ArgumentNullException(nameof(projeto));
        if (tarefa == null) throw new ArgumentNullException(nameof(tarefa));

        projeto.AdicionarTarefa(tarefa);
    }
}
