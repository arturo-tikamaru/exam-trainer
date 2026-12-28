using System.Text.Json.Serialization;

namespace ExamTrainer.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<FailureReason>))]
public enum FailureReason
{
    [JsonStringEnumMemberName("claude-missing")] ClaudeMissing,
    [JsonStringEnumMemberName("notes-missing")] NotesMissing,
    [JsonStringEnumMemberName("signed-out")] SignedOut,
    [JsonStringEnumMemberName("limit-reached")] LimitReached,
    [JsonStringEnumMemberName("timed-out")] TimedOut,
    [JsonStringEnumMemberName("offline")] Offline,
    [JsonStringEnumMemberName("invalid-draft")] InvalidDraft,
    [JsonStringEnumMemberName("unexpected")] Unexpected,
}
