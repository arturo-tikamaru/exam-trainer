using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExamTrainer.Agent.Domain;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Core;
using ExamTrainer.Core.Host;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study.Domain;
using ExamTrainer.Study.Infra;
using ExamTrainer.Study.Presentation;
using ExamTrainer.Updates.Domain;

namespace ExamTrainer;

[JsonSourceGenerationOptions(
    JsonSerializerDefaults.Web,
    AllowOutOfOrderMetadataProperties = true,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(StudyEvent))]
[JsonSerializable(typeof(StudyState))]
[JsonSerializable(typeof(SessionView))]
[JsonSerializable(typeof(StudyRecord))]
[JsonSerializable(typeof(ImmutableList<Card>))]
[JsonSerializable(typeof(ImmutableList<BackgroundTask>))]
[JsonSerializable(typeof(TaskRequest))]
[JsonSerializable(typeof(ImmutableList<TopicsChosen>))]
[JsonSerializable(typeof(ImmutableArray<Topic>))]
[JsonSerializable(typeof(ExamDraft))]
[JsonSerializable(typeof(GradesDraft))]
[JsonSerializable(typeof(CardsDraft))]
[JsonSerializable(typeof(ReportDraft))]
[JsonSerializable(typeof(Ticket))]
[JsonSerializable(typeof(ImmutableArray<TicketMessage>))]
[JsonSerializable(typeof(TicketRequest))]
[JsonSerializable(typeof(Card))]
[JsonSerializable(typeof(Answer))]
[JsonSerializable(typeof(PracticalAnswer))]
[JsonSerializable(typeof(ImmutableDictionary<string, Sketch>))]
[JsonSerializable(typeof(ImmutableDictionary<string, Diagram>))]
[JsonSerializable(typeof(MaterialView))]
[JsonSerializable(typeof(ImmutableList<QuestionOpinion>))]
[JsonSerializable(typeof(ImmutableArray<OpinionToRead>))]
[JsonSerializable(typeof(EssayGrade))]
[JsonSerializable(typeof(Reply))]
[JsonSerializable(typeof(PageNotes))]
[JsonSerializable(typeof(ImmutableArray<WebFinding>))]
[JsonSerializable(typeof(ClaudeOutput))]
[JsonSerializable(typeof(ImmutableArray<EssayToGrade>))]
[JsonSerializable(typeof(ImmutableArray<Doubt>))]
[JsonSerializable(typeof(Question))]
[JsonSerializable(typeof(Release))]
[JsonSerializable(typeof(ReleaseView))]
[JsonSerializable(typeof(McpConfig))]
[JsonSerializable(typeof(LogEntry))]
[JsonSerializable(typeof(PackageView))]
[JsonSerializable(typeof(ScreenError))]
[JsonSerializable(typeof(DoubtRequest))]
[JsonSerializable(typeof(RecordRequest))]
[JsonSerializable(typeof(DeckRequest))]
[JsonSerializable(typeof(ImmutableArray<string>))]
public sealed partial class JsonContext : JsonSerializerContext;
