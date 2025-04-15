using ToDoApp.Application.UseCases;
using ToDoApp.Core.Entities;
using Xunit;

namespace ToDoApp.UnitTests;

public class UseCasesTests
{
    [Fact]
    public void Deve_Adicionar_Tarefa_Ao_Projeto()
    {
        var projeto = new Projeto("P1", "Teste");
        var tarefa = new Tarefa("T1", "desc", Prioridade.Media, DateTime.Now.AddDays(1));

        var useCase = new AdicionarTarefaUseCase();
        useCase.Executar(projeto, tarefa);

        Assert.Single(projeto.Tarefas);
    }

    [Fact]
    public void Deve_Concluir_Tarefa()
    {
        var tarefa = new Tarefa("T1", "desc", Prioridade.Baixa, DateTime.Now.AddDays(2));
        var useCase = new ConcluirTarefaUseCase();

        useCase.Executar(tarefa);

        Assert.Equal(StatusTarefa.Concluida, tarefa.Status);
    }
}
