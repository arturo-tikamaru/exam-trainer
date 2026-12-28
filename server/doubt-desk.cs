using ExamTrainer.Claude;
using ExamTrainer.Domain;
using ExamTrainer.Storage;
using ExamTrainer.Web;

namespace ExamTrainer;

public sealed class DoubtDesk(StudySession session, SessionWork work, ClaudeClient claude, StudyNotes notes)
{
    private const int MaxCharacters = 2_000;

    public async Task AnswerAsync(int number, string text)
    {
        var (state, doubts) = session.Now;
        var exam = (state as Practicing)?.Exam ?? (state as Reviewing)?.Exam;
        var isAskable = text.Length is > 0 and <= MaxCharacters;
        if (exam is null || !isAskable || number < 1 || number > exam.Questions.Length)
            return;
        var prompt = Prompts.ForDoubt(exam.Questions[number - 1], text, doubts, state is Reviewing);
        var token = work.Token;
        using var pages = ReadPages.Create();
        try
        {
            var question = new ClaudeQuestion<Reply>(
                state,
                exam.Subject,
                prompt,
                OutputSchemas.Reply,
                JsonContext.Default.Reply,
                pages.Folder
            );
            var reply = await claude.AskAsync(question, token);
            session.Add(
                new(number, text, reply.Checked(source => notes.Verifies(exam.Subject, source, null), pages.Confirm))
            );
        }
        catch (ClaudeException error)
        {
            session.Add(new(number, text, Reply.Plain(Apology(error.Code))));
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
    }

    private static string Apology(FailureReason reason) =>
        reason switch
        {
            FailureReason.LimitReached =>
                "Has llegado al límite de uso del agente por ahora. Prueba más tarde.",
            FailureReason.SignedOut => "Abre «Iniciar sesión en Claude» en la carpeta Estudiar y vuelve a preguntármelo.",
            FailureReason.Offline => "No hay conexión a internet.",
            FailureReason.ClaudeMissing => "El programa del agente no está instalado en este ordenador. Avisa a Arturo.",
            _ => "No he podido contestar. Vuelve a preguntármelo.",
        };
}
