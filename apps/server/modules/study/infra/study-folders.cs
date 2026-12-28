using ExamTrainer.Core;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public static class StudyFolders
{
    public static string NotesOf(this AppSettings settings, Subject subject) =>
        Path.Combine(settings.StudyFolder, "notes", Subjects.FolderOf(subject));

    public static string PastExamsOf(this AppSettings settings, Subject subject) =>
        Path.Combine(settings.StudyFolder, "past-exams", Subjects.FolderOf(subject));

    public static string DeckOf(this AppSettings settings, Subject subject) =>
        Path.Combine(settings.StudyFolder, "flashcards", $"{Subjects.FolderOf(subject)}.json");
}
