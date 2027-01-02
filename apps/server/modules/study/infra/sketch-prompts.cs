using System.Collections.Immutable;
using System.Text.Json;
using ExamTrainer.Study.Domain;

namespace ExamTrainer.Study.Infra;

public static class SketchPrompts
{
    private const string OnlyWriting =
        "Solo puede contestar escribiendo: no pidas dibujar, señalar ni marcar. Pide nombrar, ordenar o explicar.";

    public static string ForExam(ImmutableDictionary<string, Sketch> sketches) =>
        sketches.IsEmpty
            ? $"\n{OnlyWriting}"
            : $"""

                En estas fotos la estudiante dibuja un trazo por zona y un programa lo corrige con la solución de clase:
                {string.Join('\n', sketches.OrderBy(sketch => sketch.Key, StringComparer.Ordinal).Select(sketch => $"- {sketch.Key}: {NamesOf(sketch.Value)}"))}
                Si haces preguntas prácticas, al menos una usa una de estas fotos. Su enunciado tiene dos frases cortas: la primera pide señalar en la foto todas sus zonas, con estos nombres, sin decir dónde están; la segunda pide explicar algo por escrito, por ejemplo las anchuras o qué falta del dominio público.
                Sus puntos clave son de 3 a 5 y tratan solo de lo que se explica por escrito: nunca de dónde empieza, acaba o está una zona en la foto.
                En las demás preguntas: {OnlyWriting}
                """;

    public static string Describe(Question question)
    {
        if (question is not EssayQuestion { Sketch: { } sketch } essay)
            return JsonSerializer.Serialize(question, JsonContext.Default.Question);
        return $"""
            {JsonSerializer.Serialize(essay with { Sketch = null }, JsonContext.Default.Question)}
            Además dibuja en la foto un trazo para {NamesOf(sketch)}. Eso lo corrige el programa con la solución de clase y tú no lo ves ni puedes cambiarlo.
            """;
    }

    private static string NamesOf(Sketch sketch) => string.Join(", ", sketch.Zones.Select(zone => zone.Name));
}
