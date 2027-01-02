using ExamTrainer.Study.Application;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;

namespace ExamTrainer.Study;

public static class StudyModule
{
    public static IServiceCollection AddStudy(this IServiceCollection services) =>
        services
            .AddSingleton<IStudyNotes, StudyNotes>()
            .AddSingleton<IMaterialImport, MaterialImport>()
            .AddSingleton<IOpinionStore, OpinionStore>()
            .AddSingleton<IRecordStore, RecordStore>()
            .AddSingleton<IDeckStore, DeckStore>()
            .AddSingleton<ITicketStore, TicketStore>()
            .AddSingleton<ITaskStore, TaskStore>()
            .AddSingleton<ITopicStore, TopicStore>()
            .AddSingleton<ISessionStore, SessionStore>()
            .AddSingleton<StudyClaude>()
            .AddSingleton<StudyMaterial>()
            .AddSingleton<ReportChecker>()
            .AddSingleton<IStudyJobs, ClaudeJobs>()
            .AddSingleton<IDoubtAnswers, DoubtAnswers>()
            .AddSingleton<StudyArchive>()
            .AddSingleton<JobGuard>()
            .AddSingleton<TaskBoard>()
            .AddSingleton<TaskRequests>()
            .AddSingleton<TodayPlan>()
            .AddSingleton<SessionWork>()
            .AddSingleton<StudySession>()
            .AddSingleton<DoubtDesk>();
}
