namespace ExamTrainer.Claude;

public static class OutputSchemas
{
    private const string Source = """
        {"type":"object","additionalProperties":false,"required":["document","section","quote"],
        "properties":{"document":{"type":"string"},"section":{"type":"string"},
        "quote":{"type":"string"}}}
        """;

    private const string Choice = """
        {"type":"object","additionalProperties":false,
        "required":["prompt","options","correctIndex","explanation","source"],"properties":{
        "prompt":{"type":"string"},
        "options":{"type":"array","minItems":4,"maxItems":4,"items":{"type":"string"}},
        "correctIndex":{"type":"integer","minimum":0,"maximum":3},
        "explanation":{"type":"string"},"image":{"type":"string"},"source":@source}}
        """;

    private const string Essay = """
        {"type":"object","additionalProperties":false,
        "required":["prompt","keyPoints","source"],"properties":{
        "prompt":{"type":"string"},
        "keyPoints":{"type":"array","minItems":3,"items":{"type":"object","additionalProperties":false,
        "required":["text","quote"],"properties":{"text":{"type":"string"},"quote":{"type":"string"}}}},
        "image":{"type":"string"},"source":@source}}
        """;

    private const string Card = """
        {"type":"object",
        "additionalProperties":false,"required":["front","back","source"],"properties":{
        "front":{"type":"string"},"back":{"type":"string"},"image":{"type":"string"},"source":@source}}
        """;

    private const string Grade = """
        {"type":"object","additionalProperties":false,
        "required":["questionId","coveredKeyPoints","comment"],"properties":{
        "questionId":{"type":"string"},
        "coveredKeyPoints":{"type":"array","items":{"type":"integer","minimum":0}},
        "comment":{"type":"string"}}}
        """;

    public static readonly string Exam = Expand(
        """
        {"type":"object","additionalProperties":false,"required":["choices","essays"],"properties":{
        "choices":{"type":"array","items":@choice},
        "essays":{"type":"array","items":@essay}}}
        """
    );

    public static readonly string Grades = Expand(
        """
        {"type":"object","additionalProperties":false,"required":["grades"],"properties":{
        "grades":{"type":"array","items":@grade}}}
        """
    );

    public static readonly string Cards = Expand(
        """
        {"type":"object","additionalProperties":false,"required":["cards"],"properties":{
        "cards":{"type":"array","minItems":1,"items":@card}}}
        """
    );

    public static readonly string Reply = Expand(
        """
        {"type":"object","additionalProperties":false,"required":["paragraphs","sources","web"],
        "properties":{"paragraphs":{"type":"array","minItems":1,"items":{"type":"string"}},
        "sources":{"type":"array","items":@source},
        "web":{"type":"array","maxItems":3,"items":{"type":"object","additionalProperties":false,
        "required":["statement","url","quote"],"properties":{"statement":{"type":"string"},
        "url":{"type":"string"},"quote":{"type":"string"}}}}}}
        """
    );

    public const string PageNotes = """
        {"type":"object","additionalProperties":false,"required":["findings"],"properties":{
        "findings":{"type":"array","maxItems":6,"items":{"type":"object","additionalProperties":false,
        "required":["statement","quote"],"properties":{"statement":{"type":"string"},
        "quote":{"type":"string"}}}}}}
        """;

    public static readonly string Report = Expand(
        """
        {"type":"object","additionalProperties":false,"required":["outcome","message"],
        "properties":{"outcome":{"type":"string","enum":["fixed","correct","asking"]},
        "message":{"type":"string"},"source":@source,"choice":@choice,"essay":@essay,"grade":@grade,"card":@card}}
        """
    );

    private static string Expand(string schema) =>
        schema
            .Replace("@choice", Choice, StringComparison.Ordinal)
            .Replace("@essay", Essay, StringComparison.Ordinal)
            .Replace("@card", Card, StringComparison.Ordinal)
            .Replace("@grade", Grade, StringComparison.Ordinal)
            .Replace("@source", Source, StringComparison.Ordinal);
}
