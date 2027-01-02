using System.Text.Json.Serialization;
using ExamTrainer.Study.Application;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Presentation;

public sealed record DoubtRequest(int Number, string Text);

public sealed record RecordRequest(string Id);

public sealed record DeckRequest(Subject Subject);

public sealed record TicketRequest(string Id, bool IsClosing);

[JsonConverter(typeof(JsonStringEnumConverter<TaskAction>))]
public enum TaskAction
{
    [JsonStringEnumMemberName("open")] Open,
    [JsonStringEnumMemberName("retry")] Retry,
    [JsonStringEnumMemberName("discard")] Discard,
}

public sealed record TaskRequest(string Id, TaskAction Action);

public sealed record MaterialView(int Files);

public static class StudyRoutes
{
    public static void MapStudy(this WebApplication app)
    {
        app.MapGet("/api/session", (StudySession session) => session.View);
        app.MapPost(
            "/api/events",
            (StudyEvent happened, StudySession session) =>
            {
                session.Apply(happened);
                return session.View;
            }
        );
        app.MapPost(
            "/api/doubts",
            async (DoubtRequest doubt, DoubtDesk desk, StudySession session) =>
            {
                await desk.AnswerAsync(doubt.Number, doubt.Text.Trim());
                return session.View;
            }
        );
        app.MapGet(
            "/api/images/{folder}/{name}",
            (string folder, string name, IStudyNotes notes) =>
                Subjects.All.Where(subject => Subjects.FolderOf(subject) == folder)
                    .Select(subject => notes.ImageOf(subject, name))
                    .FirstOrDefault()
                    is { } path
                    ? Results.File(path, "image/jpeg")
                    : Results.NotFound()
        );
        app.MapPost(
            "/api/material",
            async (HttpRequest request, IMaterialImport material) =>
                await material.AddAsync(request.Body, request.HttpContext.RequestAborted) is { } files
                    ? Results.Ok(new MaterialView(files))
                    : Results.BadRequest()
        );
        app.MapPost(
            "/api/records",
            (RecordRequest request, StudySession session) =>
            {
                session.Open(request.Id);
                return session.View;
            }
        );
        app.MapPost(
            "/api/tickets",
            (TicketRequest request, StudySession session) =>
            {
                session.UpdateTicket(request.Id, request.IsClosing);
                return session.View;
            }
        );
        app.MapPost(
            "/api/tasks",
            (TaskRequest request, TaskBoard board, StudySession session) =>
            {
                if (request.Action == TaskAction.Open)
                    session.OpenTask(request.Id);
                else if (request.Action == TaskAction.Retry)
                    board.Retry(request.Id);
                else
                    board.Discard(request.Id);
                return session.View;
            }
        );
        app.MapPost(
            "/api/decks",
            (DeckRequest request, IDeckStore decks, StudySession session) =>
            {
                session.Apply(new DeckOpened(request.Subject, decks.Due(request.Subject)));
                return session.View;
            }
        );
    }
}
