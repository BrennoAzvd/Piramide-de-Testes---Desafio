namespace ToDoApp.Core.Entities;

public class Projeto
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public List<Tarefa> Tarefas { get; private set; } = new();

    public Projeto(string nome, string descricao)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do projeto é obrigatório.");

        Nome = nome;
        Descricao = descricao;
    }

    public void AdicionarTarefa(Tarefa tarefa)
    {
        if (tarefa == null) throw new ArgumentNullException(nameof(tarefa));

        var altas = Tarefas.Count(t => t.Prioridade == Prioridade.Alta);
        if (tarefa.Prioridade == Prioridade.Alta && altas >= 2)
            throw new InvalidOperationException("Não é permitido mais de 2 tarefas de alta prioridade.");

        Tarefas.Add(tarefa);
    }

    public bool EhValido()
    {
        return Tarefas.Any();
    }
}
