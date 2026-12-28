using ExamTrainer.Agent.Application;
using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Application;

public sealed class DoubtDesk(StudySession session, SessionWork work, IDoubtAnswers answers)
{
    private const int MaxCharacters = 2_000;

    public async Task AnswerAsync(int number, string text)
    {
        var (state, doubts) = session.Now;
        var exam = (state as Practicing)?.Exam ?? (state as Reviewing)?.Exam;
        var isAskable = text.Length is > 0 and <= MaxCharacters;
        if (exam is null || !isAskable || number < 1 || number > exam.Questions.Length)
            return;
        var token = work.Token;
        try
        {
            session.Add(new(number, text, await answers.AnswerAsync(new(state, exam, number, text, doubts), token)));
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
