using System;
using ToDoApp.Core.Entities;
using ToDoApp.Application.UseCases;
using Xunit;

namespace ToDoApp.SystemTests;

public class SistemaDeTarefasTests
{
    [Fact]
    public void Deve_Criar_Projeto_Adicionar_Tarefa_Concluir_Tarefa()
    {
        // 1. Criar projeto
        var projeto = new Projeto("Sistema de Tarefas", "Teste completo");

        // 2. Criar tarefa e adicionar ao projeto
        var tarefa = new Tarefa("Implementar login", "Desenvolver tela de login", Prioridade.Media, DateTime.Now.AddDays(3));
        var adicionarTarefa = new AdicionarTarefaUseCase();
        adicionarTarefa.Executar(projeto, tarefa);

        Assert.Single(projeto.Tarefas);

        // 3. Concluir tarefa
        var concluirTarefa = new ConcluirTarefaUseCase();
        concluirTarefa.Executar(tarefa);

        Assert.Equal(StatusTarefa.Concluida, tarefa.Status);
    }

    [Fact]
    public void Projeto_Com_Tarefa_Alta_Deve_Respeitar_Regra_De_Prioridade()
    {
        var projeto = new Projeto("Projeto Prioridade", "teste");

        var alta1 = new Tarefa("Alta 1", "desc", Prioridade.Alta, DateTime.Now.AddDays(2));
        var alta2 = new Tarefa("Alta 2", "desc", Prioridade.Alta, DateTime.Now.AddDays(2));
        var alta3 = new Tarefa("Alta 3", "desc", Prioridade.Alta, DateTime.Now.AddDays(2));

        var adicionar = new AdicionarTarefaUseCase();
        adicionar.Executar(projeto, alta1);
        adicionar.Executar(projeto, alta2);

        // Este deve falhar
        Assert.Throws<InvalidOperationException>(() => adicionar.Executar(projeto, alta3));
    }
}
