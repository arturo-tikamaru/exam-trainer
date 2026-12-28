namespace ExamTrainer.Agent.Domain;

public interface IPageReader
{
    Task<string?> ReadAsync(Uri address);
}
