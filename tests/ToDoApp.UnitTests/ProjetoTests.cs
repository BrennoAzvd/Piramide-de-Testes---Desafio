using ToDoApp.Core.Entities;
using Xunit;

namespace ToDoApp.UnitTests;

public class ProjetoTests
{
    [Fact]
    public void Deve_Criar_Projeto_Com_Dados_Validos()
    {
        var projeto = new Projeto("App ToDo", "Descrição");
        Assert.Equal("App ToDo", projeto.Nome);
    }

    [Fact]
    public void Nao_Deve_Permitir_Mais_De_Duas_Tarefas_Alta_Prioridade()
    {
        var projeto = new Projeto("Teste", "...");
        var t1 = new Tarefa("1", "desc", Prioridade.Alta, DateTime.Now.AddDays(1));
        var t2 = new Tarefa("2", "desc", Prioridade.Alta, DateTime.Now.AddDays(1));
        var t3 = new Tarefa("3", "desc", Prioridade.Alta, DateTime.Now.AddDays(1));

        projeto.AdicionarTarefa(t1);
        projeto.AdicionarTarefa(t2);

        Assert.Throws<InvalidOperationException>(() => projeto.AdicionarTarefa(t3));
    }

    [Fact]
    public void Projeto_Deve_Ser_Invalido_Sem_Tarefas()
    {
        var projeto = new Projeto("Projeto sem tarefa", "desc");
        Assert.False(projeto.EhValido());
    }
}
