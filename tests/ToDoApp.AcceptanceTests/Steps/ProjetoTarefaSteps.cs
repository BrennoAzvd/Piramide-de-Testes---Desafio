using System;
using TechTalk.SpecFlow;
using ToDoApp.Core.Entities;
using ToDoApp.Application.UseCases;
using Xunit;

namespace ToDoApp.AcceptanceTests.Steps;

[Binding]
public class ProjetoTarefaSteps
{
    private Projeto _projeto;
    private Tarefa _tarefa;
    private Exception _exception;

    [Given(@"que eu tenha um novo projeto")]
    public void DadoQueEuTenhaUmNovoProjeto()
    {
        _projeto = new Projeto("Projeto BDD", "Testando com SpecFlow");
    }

    [When(@"eu adicionar uma tarefa válida")]
    public void QuandoEuAdicionarUmaTarefaValida()
    {
        _tarefa = new Tarefa("Tarefa de teste", "desc", Prioridade.Media, DateTime.Now.AddDays(2));
        var useCase = new AdicionarTarefaUseCase();
        useCase.Executar(_projeto, _tarefa);
    }

    [Then(@"o projeto deve conter (.*) tarefa")]
    public void EntaoOProjetoDeveConterTarefa(int quantidade)
    {
        Assert.Equal(quantidade, _projeto.Tarefas.Count);
    }

    [Given(@"que eu tenha uma tarefa válida")]
    public void DadoQueEuTenhaUmaTarefaValida()
    {
        _tarefa = new Tarefa("Tarefa concluível", "desc", Prioridade.Baixa, DateTime.Now.AddDays(2));
    }

    [When(@"eu concluir a tarefa")]
    public void QuandoEuConcluirATarefa()
    {
        var useCase = new ConcluirTarefaUseCase();
        useCase.Executar(_tarefa);
    }

    [Then(@"a tarefa deve estar marcada como concluída")]
    public void EntaoATarefaDeveEstarMarcadaComoConcluida()
    {
        Assert.Equal(StatusTarefa.Concluida, _tarefa.Status);
    }

    [Given(@"que eu tenha um projeto com duas tarefas de alta prioridade")]
    public void DadoQueEuTenhaUmProjetoComDuasTarefasDeAltaPrioridade()
    {
        _projeto = new Projeto("Alta Prioridade", "...");
        var t1 = new Tarefa("Alta 1", "", Prioridade.Alta, DateTime.Now.AddDays(1));
        var t2 = new Tarefa("Alta 2", "", Prioridade.Alta, DateTime.Now.AddDays(1));
        _projeto.AdicionarTarefa(t1);
        _projeto.AdicionarTarefa(t2);
    }

    [When(@"eu tentar adicionar uma terceira tarefa de alta prioridade")]
    public void QuandoEuTentarAdicionarUmaTerceiraTarefaDeAltaPrioridade()
    {
        var t3 = new Tarefa("Alta 3", "", Prioridade.Alta, DateTime.Now.AddDays(1));
        var useCase = new AdicionarTarefaUseCase();
        try
        {
            useCase.Executar(_projeto, t3);
        }
        catch (Exception ex)
        {
            _exception = ex;
        }
    }

    [Then(@"deve ser exibido um erro")]
    public void EntaoDeveSerExibidoUmErro()
    {
        Assert.NotNull(_exception);
        Assert.IsType<InvalidOperationException>(_exception);
    }
}
