namespace ToDoApp.Core.Entities;

public enum Prioridade
{
    Baixa,
    Media,
    Alta
}

public enum StatusTarefa
{
    Pendente,
    Concluida
}

public class Tarefa
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }
    public Prioridade Prioridade { get; private set; }
    public StatusTarefa Status { get; private set; } = StatusTarefa.Pendente;
    public DateTime DataCriacao { get; private set; } = DateTime.Now;
    public DateTime DataVencimento { get; private set; }

    public Tarefa(string titulo, string descricao, Prioridade prioridade, DateTime dataVencimento)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("Título é obrigatório.");

        if (dataVencimento <= DateTime.Now)
            throw new ArgumentException("Data de vencimento deve ser futura.");

        Titulo = titulo;
        Descricao = descricao;
        Prioridade = prioridade;
        DataVencimento = dataVencimento;
    }

    public void Concluir()
    {
        if (DateTime.Now > DataVencimento)
            throw new InvalidOperationException("Não é possível concluir tarefa vencida.");

        Status = StatusTarefa.Concluida;
    }
}
