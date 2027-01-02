using System.Collections.Immutable;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class StudyMaterial(IStudyNotes notes, IRecordStore records, IDeckStore decks, ITaskStore tasks, IOpinionStore opinions)
{
    private const int LettersPerSitting = 4 * NoteParts.TargetLength;

    public string ForExam(ExamRequest request)
    {
        var prepared = tasks.QuestionsOf(request.Subject);
        var notRepeated = prepared.IsEmpty
            ? ""
            : $"\nYa tiene preparadas estas preguntas, no las repitas:\n{string.Join('\n', prepared.Select(question => $"- {question.Prompt}"))}";
        return ForFormat(request, prepared.Select(question => question.Source.Quote)) + notRepeated + NotMistakes(request.Subject) + OpinionPrompts.ForExam(OpinionsOn(request.Subject)) + PracticePrompts.ForExam(PracticeFor(request, prepared)) + Limit(request.Subject, request.Topics);
    }

    private Practice PracticeFor(ExamRequest request, ImmutableArray<Question> prepared)
    {
        var unwanted = OpinionsOn(request.Subject).Where(opinion => opinion.Opinion == Opinion.OutOfScope).Select(opinion => opinion.Image);
        var practice = notes.PracticeOf(request.Subject).Without([.. unwanted.OfType<string>()]);
        var rotation = new PracticeRotation(practice, records.RecordsOf(request.Subject), prepared);
        return practice.Only(rotation.Pick(ExamBlueprint.For(request).Images, request.Format == ExamFormat.Mistakes));
    }

    private IEnumerable<QuestionOpinion> OpinionsOn(Subject subject) =>
        opinions.NewestFirst.Where(opinion => opinion.Subject == subject);

    private string NotMistakes(Subject subject) =>
        PracticePrompts.NotMistakes(
            records.RecordsOf(subject).SelectMany(record => record.Review.Exam.Questions).Where(notes.PracticeOf(subject).IsOutdated)
        );

    private string ForFormat(ExamRequest request, IEnumerable<string> preparedQuotes) =>
        request.Format switch
        {
            ExamFormat.Full => Describe(notes.PartsOf(request.Subject, request.Topics)),
            ExamFormat.Mistakes => "",
            _ => Pick(request.Subject, request.Topics, [.. records.QuotesOf(request.Subject), .. preparedQuotes]),
        };

    public string ForCards(Subject subject, ImmutableArray<string>? topics) =>
        Pick(subject, topics, decks.QuotesOf(subject)) + NotMistakes(subject) + Limit(subject, topics);

    private string Pick(
        Subject subject,
        ImmutableArray<string>? topics,
        IReadOnlyCollection<string> usedQuotes
    ) =>
        Describe(NoteParts.LeastUsed(notes.PartsOf(subject, topics), usedQuotes, LettersPerSitting));

    private string Limit(Subject subject, ImmutableArray<string>? topics)
    {
        if (topics is not { } chosen)
            return "";
        var titles = notes.TopicsOf(subject).Where(topic => chosen.Contains(topic.Id)).Select(topic => $"- Tema {topic.Id}: {topic.Title}");
        return $"""

            De momento solo ha estudiado estos temas:
            {string.Join('\n', titles)}
            Pregunta solo de ellos, aunque plan.md, las imágenes o sus exámenes anteriores traigan otros. También las preguntas de desarrollo y las imágenes tienen que ser de estos temas; si no hay imágenes suficientes, pon menos. Un programa borra las preguntas cuya cita no esté en el texto de estos temas.
            """;
    }

    private static string Describe(ImmutableArray<NotePart> parts) =>
        $"""
        Estos son los trozos de los apuntes que tocan esta vez. Léelos enteros y saca de ellos la materia, tocando todos los trozos que puedas, también los detalles que plan.md no menciona. Sáltate lo que plan.md diga que no entra y los trozos sin materia. Lo que va tras "Texto de las imágenes" estaba dentro de las diapositivas de esa página.
        {string.Join('\n', parts.Select((part, index) => $"<trozo numero=\"{index + 1}\" archivo=\"{part.Document}\">\n{part.Text}</trozo>"))}
        """;
}
