using System.Collections.Immutable;

namespace ExamTrainer.Study.Domain;

public interface IStudyNotes
{
    ImmutableArray<Topic> TopicsOf(Subject subject);
    ImmutableArray<NotePart> PartsOf(Subject subject, ImmutableArray<string>? chosen = null);
    bool Verifies(Subject subject, Source source, string? image, ImmutableArray<string>? chosen = null);
    string? ImageOf(Subject subject, string name);
}
