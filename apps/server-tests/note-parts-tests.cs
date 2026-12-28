using ExamTrainer.Core;
using ExamTrainer.Study.Domain;
using FsCheck.Xunit;
using Xunit;

namespace ExamTrainer.Tests;

public class NotePartsTests
{
    [Property]
    public void Splitting_never_loses_text(string[] lines, byte repeats)
    {
        var text = string.Join('\n', Enumerable.Repeat(string.Join('\n', lines), repeats));
        var joined = string.Concat(NoteParts.Split("apuntes.txt", text).Select(part => part.Text));
        Assert.Equal(Quotes.Simplify(text), Quotes.Simplify(joined));
    }

    [Fact]
    public void Long_notes_are_split_into_readable_parts()
    {
        var text = string.Join('\n', Enumerable.Range(0, 1000).Select(number => $"Línea {number} de los apuntes"));
        var parts = NoteParts.Split("apuntes.txt", text);
        Assert.True(parts.Length > 1);
        Assert.All(parts, part => Assert.InRange(part.Text.Length, 1, NoteParts.TargetLength + 1));
    }

    [Fact]
    public void Parts_that_were_never_asked_come_first()
    {
        string[] sentences = ["las ballenas francas tienen callosidades", "los zifios bucean a gran profundidad", "la yubarta canta en la época de cría"];
        var parts = sentences.Select(sentence => new NotePart("apuntes.txt", sentence));
        var picked = NoteParts.LeastUsed(parts, [sentences[0], sentences[2]], 5);
        Assert.Equal(sentences[1], Assert.Single(picked).Text);
    }
}
