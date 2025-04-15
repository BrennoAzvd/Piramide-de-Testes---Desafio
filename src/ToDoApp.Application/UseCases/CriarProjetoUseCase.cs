using ToDoApp.Core.Entities;

namespace ToDoApp.Application.UseCases;

public class CriarProjetoUseCase
{
    public Projeto Executar(string nome, string descricao)
    {
        var projeto = new Projeto(nome, descricao);

        if (!projeto.EhValido())
            throw new InvalidOperationException("O projeto precisa ter pelo menos uma tarefa para ser válido.");

        return projeto;
    }
}
