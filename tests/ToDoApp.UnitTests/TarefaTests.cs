using ToDoApp.Core.Entities;
using Xunit;

namespace ToDoApp.UnitTests;

public class TarefaTests
{
    [Fact]
    public void Deve_Criar_Tarefa_Com_Dados_Validos()
    {
        var tarefa = new Tarefa("Título", "Descrição", Prioridade.Media, DateTime.Now.AddDays(3));
        Assert.Equal("Título", tarefa.Titulo);
    }

    [Fact]
    public void Deve_Lancar_Erro_Se_Titulo_Estiver_Vazio()
    {
        Assert.Throws<ArgumentException>(() =>
            new Tarefa("", "desc", Prioridade.Baixa, DateTime.Now.AddDays(1))
        );
    }

    [Fact]
    public void Nao_Deve_Concluir_Tarefa_Vencida()
    {
        var tarefa = new Tarefa("Tarefa vencida", "desc", Prioridade.Baixa, DateTime.Now.AddDays(2));

        // Simula que a tarefa venceu (ajustando manualmente o campo privado)
        typeof(Tarefa)
            .GetProperty("DataVencimento")!
            .SetValue(tarefa, DateTime.Now.AddDays(-1));

        Assert.Throws<InvalidOperationException>(() => tarefa.Concluir());
    }


    [Fact]
    public void Deve_Concluir_Tarefa_Se_Valida()
    {
        var tarefa = new Tarefa("Teste", "desc", Prioridade.Baixa, DateTime.Now.AddDays(2));
        tarefa.Concluir();
        Assert.Equal(StatusTarefa.Concluida, tarefa.Status);
    }
}
