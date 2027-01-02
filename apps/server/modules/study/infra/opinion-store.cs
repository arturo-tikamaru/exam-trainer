using System.Collections.Immutable;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class OpinionStore(AppSettings settings) : IOpinionStore
{
    private readonly string path = Path.Combine(settings.StudyFolder, "opinions.json");
    private volatile ImmutableList<QuestionOpinion>? saved;

    public ImmutableList<QuestionOpinion> NewestFirst =>
        saved ??= JsonFiles.Read(path, JsonContext.Default.ImmutableListQuestionOpinion) ?? [];

    public void Save(QuestionOpinion opinion) => Write(Without(opinion.QuestionId).Insert(0, opinion));

    public void Forget(string questionId) => Write(Without(questionId));

    private ImmutableList<QuestionOpinion> Without(string questionId) =>
        NewestFirst.RemoveAll(opinion => opinion.QuestionId == questionId);

    private void Write(ImmutableList<QuestionOpinion> changed)
    {
        saved = changed;
        JsonFiles.Write(path, changed, JsonContext.Default.ImmutableListQuestionOpinion);
    }
}
