using ToDoApp.Core.Entities;
using Xunit;

namespace ToDoApp.IntegrationTests;

public class ProjetoTarefaIntegrationTests
{
    [Fact]
    public void Projeto_Deve_Aceitar_Tarefas_E_Calcular_Status_Valido()
    {
        var projeto = new Projeto("Projeto Integração", "Teste");
        var tarefa1 = new Tarefa("Tarefa 1", "desc", Prioridade.Media, DateTime.Now.AddDays(2));
        var tarefa2 = new Tarefa("Tarefa 2", "desc", Prioridade.Baixa, DateTime.Now.AddDays(3));

        projeto.AdicionarTarefa(tarefa1);
        projeto.AdicionarTarefa(tarefa2);

        Assert.True(projeto.Tarefas.Count == 2);
        Assert.True(projeto.EhValido());
    }

    [Fact]
    public void Projeto_Deve_Respeitar_Limite_De_Tarefas_Alta_Prioridade()
    {
        var projeto = new Projeto("Projeto com Alta Prioridade", "desc");

        projeto.AdicionarTarefa(new Tarefa("Alta 1", "desc", Prioridade.Alta, DateTime.Now.AddDays(1)));
        projeto.AdicionarTarefa(new Tarefa("Alta 2", "desc", Prioridade.Alta, DateTime.Now.AddDays(1)));

        var terceiraAlta = new Tarefa("Alta 3", "desc", Prioridade.Alta, DateTime.Now.AddDays(1));

        Assert.Throws<InvalidOperationException>(() => projeto.AdicionarTarefa(terceiraAlta));
    }

    [Fact]
    public void Remover_Tarefa_De_Projeto_Deve_Atualizar_Lista()
    {
        var projeto = new Projeto("Remoção", "desc");
        var tarefa = new Tarefa("Removível", "desc", Prioridade.Media, DateTime.Now.AddDays(1));

        projeto.AdicionarTarefa(tarefa);
        Assert.Single(projeto.Tarefas);

        projeto.Tarefas.Remove(tarefa);

        Assert.Empty(projeto.Tarefas);
    }
}
