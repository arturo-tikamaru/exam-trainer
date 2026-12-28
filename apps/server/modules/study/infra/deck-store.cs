using System.Collections.Concurrent;
using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class DeckStore(AppSettings settings, TimeProvider clock) : IDeckStore
{
    private readonly Lock gate = new();
    private readonly ConcurrentDictionary<Subject, ImmutableList<Card>> decks = new(
        Subjects.All.Select(subject =>
            KeyValuePair.Create(
                subject,
                JsonFiles.Read(settings.DeckOf(subject), JsonContext.Default.ImmutableListCard) ?? []
            )
        )
    );

    public IReadOnlyList<DeckSummary> Summaries =>
        [.. decks.Select(deck => new DeckSummary(deck.Key, deck.Value.Count, Due(deck.Key).Count))];

    public ImmutableArray<string> FrontsOf(Subject subject) =>
        [.. decks[subject].Select(card => card.Front)];

    public ImmutableArray<string> QuotesOf(Subject subject) =>
        [.. decks[subject].Select(card => card.Source.Quote)];

    public ImmutableList<Card> Due(Subject subject) =>
        [.. decks[subject].Where(card => card.DueAt <= clock.GetUtcNow()).OrderBy(card => card.DueAt)];

    public ImmutableList<Card> Add(Subject subject, ImmutableArray<CardDraft> drafts)
    {
        var added = drafts
            .Select(card => new Card(
                Guid.NewGuid().ToString("N"),
                card.Front,
                card.Back,
                card.Source,
                0,
                DateTimeOffset.UnixEpoch
            )
            {
                Image = card.Image,
            })
            .ToImmutableList();
        Change(subject, cards => cards.AddRange(added));
        return added;
    }

    public void Grade(Subject subject, string id, bool isKnown)
    {
        var now = clock.GetUtcNow();
        var examDay = Subjects.ExamDayOf(subject);
        Change(
            subject,
            cards => cards.ConvertAll(card => card.Id == id ? CardStudy.Schedule(card, isKnown, now, examDay) : card)
        );
    }

    public Card? Find(Subject subject, string id) => decks[subject].Find(card => card.Id == id);

    public void Replace(Subject subject, Card corrected) =>
        Change(subject, cards => cards.ConvertAll(card => card.Id == corrected.Id ? corrected : card));

    private void Change(Subject subject, Func<ImmutableList<Card>, ImmutableList<Card>> next)
    {
        lock (gate)
        {
            decks[subject] = next(decks[subject]);
            JsonFiles.Write(settings.DeckOf(subject), decks[subject], JsonContext.Default.ImmutableListCard);
        }
    }
}
