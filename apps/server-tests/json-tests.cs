using System.Text.Json;
using ExamTrainer.Study.Domain;
using FsCheck.Xunit;
using Xunit;

namespace ExamTrainer.Tests;

public class JsonTests
{
    [Property]
    public void Any_state_survives_being_saved(byte[] choices)
    {
        var state = Samples.Run(choices.Select(choice => Samples.Events[choice % Samples.Events.Length]));
        var json = JsonSerializer.Serialize(state, JsonContext.Default.StudyState);
        var loaded = JsonSerializer.Deserialize(json, JsonContext.Default.StudyState);
        Assert.Equal(json, JsonSerializer.Serialize(loaded!, JsonContext.Default.StudyState));
    }

    [Theory]
    [InlineData("""{"type":"exam-drafted","exam":null}""")]
    [InlineData("""{"type":"claude-failed","reason":"offline"}""")]
    [InlineData("""{"type":"deck-opened","subject":"cetacean-biology","cards":[]}""")]
    [InlineData("""{"type":"unknown"}""")]
    public void The_browser_cannot_send_internal_events(string json) =>
        Assert.ThrowsAny<JsonException>(() =>
            JsonSerializer.Deserialize(json, JsonContext.Default.StudyEvent)
        );
}
