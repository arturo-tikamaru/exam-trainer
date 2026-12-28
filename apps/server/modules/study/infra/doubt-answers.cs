using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public sealed class DoubtAnswers(StudyClaude claude, IStudyNotes notes) : IDoubtAnswers
{
    public async Task<Reply> AnswerAsync(DoubtAsked asked, CancellationToken cancellation)
    {
        var (state, exam, number, text, previous) = asked;
        using var pages = claude.OpenPages();
        var question = new ClaudeQuestion<Reply>(
            state,
            exam.Subject,
            Prompts.ForDoubt(exam.Questions[number - 1], text, previous, state is Reviewing),
            OutputSchemas.Reply,
            JsonContext.Default.Reply
        );
        var reply = await claude.AskAsync(question, cancellation, pages);
        return reply.Checked(source => notes.Verifies(exam.Subject, source, null), pages.Confirm);
    }
}
