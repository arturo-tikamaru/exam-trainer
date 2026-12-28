using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class TicketStore : ITicketStore
{
    private readonly string folder;
    private readonly Dictionary<string, Ticket> tickets;

    public TicketStore(AppSettings settings)
    {
        folder = Path.Combine(settings.StudyFolder, "tickets");
        tickets = Directory
            .CreateDirectory(folder)
            .EnumerateFiles("*.json")
            .Select(file => JsonFiles.Read(file.FullName, JsonContext.Default.Ticket))
            .OfType<Ticket>()
            .ToDictionary(ticket => ticket.Id);
    }

    public IReadOnlyList<Ticket> All =>
        [
            .. tickets
                .Values.OrderBy(ticket => ticket.ClosedAt is not null)
                .ThenByDescending(ticket => ticket.OpenedAt),
        ];

    public Ticket? Find(string id) => tickets.GetValueOrDefault(id);

    public void Save(Ticket ticket)
    {
        tickets[ticket.Id] = ticket;
        JsonFiles.Write(Path.Combine(folder, $"{ticket.Id}.json"), ticket, JsonContext.Default.Ticket);
    }
}
