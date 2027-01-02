using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public static class PracticePrompts
{
    private const string OnlyWriting =
        "Solo puede contestar escribiendo: no pidas dibujar, señalar, marcar ni colocar. Pide nombrar, ordenar o explicar.";

    public static string ForExam(Practice practice) =>
        practice.IsEmpty
            ? $"\n{OnlyWriting}"
            : $"""

                Estas imágenes tienen una parte que corrige un programa con la solución de clase.
                Fotos: dibuja un trazo por zona.
                {List(practice.Sketches, NamesOf)}
                Esquemas: escribe un nombre en cada casilla vacía.
                {List(practice.Diagrams, NamesOf)}
                Las preguntas prácticas usan justo estas imágenes, una en cada una. Las ha elegido el programa según lo que ya ha practicado: no las cambies por otras de images/catalog.md.
                El enunciado tiene dos frases cortas. En una foto, la primera pide señalar todas sus zonas, con estos nombres, sin decir dónde están. En un esquema, pregunta en qué zonas se divide y pide colocarlas en la imagen, sin decir ningún nombre de las casillas. La segunda frase pide explicar algo por escrito.
                Sus puntos clave son de 3 a 5 y tratan solo de lo que se explica por escrito: nunca de dónde está una zona ni de qué nombre va en una casilla.
                En las demás preguntas: {OnlyWriting}
                """;

    public static string NotMistakes(IEnumerable<Question> outdated) =>
        string.Join(", ", outdated.Select(question => question.Id)) is { Length: > 0 } ids
            ? $"\nEstas preguntas de past-exams pedían situar zonas en una imagen y solo dejaban escribir. No cuentan como falladas: {ids}."
            : "";

    public static string Describe(Question question)
    {
        if (question is not EssayQuestion essay)
            return JsonSerializer.Serialize(question, JsonContext.Default.Question);
        var text = JsonSerializer.Serialize(WithoutPractice(essay), JsonContext.Default.Question);
        var task =
            essay.Sketch is { } sketch ? $"dibuja en la foto un trazo para {NamesOf(sketch)}"
            : essay.Diagram is { } diagram ? $"escribe en las casillas del esquema {NamesOf(diagram)}"
            : null;
        return task is null
            ? text
            : $"{text}\nAdemás {task}. Eso lo corrige el programa con la solución de clase y tú no lo ves ni puedes cambiarlo.";
    }

    public static EssayQuestion WithoutPractice(EssayQuestion essay) => essay with { Sketch = null, Diagram = null };

    private static string List<T>(ImmutableDictionary<string, T> images, Func<T, string> namesOf) =>
        string.Join(
            '\n',
            images
                .OrderBy(image => image.Key, StringComparer.Ordinal)
                .Select(image => $"- {image.Key}: {namesOf(image.Value)}")
        );

    private static string NamesOf(Sketch sketch) => string.Join(", ", sketch.Zones.Select(zone => zone.Name));

    private static string NamesOf(Diagram diagram) => string.Join(", ", diagram.Boxes.Select(box => box.Name));
}
