using System.Text;

namespace ExamTrainer.Core;

public static class Quotes
{
    private const int MinimumLetters = 20;
    private const string Accented = "áàâäéèêëíìîïóòôöúùûüñç";
    private const string Plain = "aaaaeeeeiiiioooouuuunc";

    public static bool IsIn(string simplifiedText, string quote)
    {
        var letters = Simplify(quote);
        return letters.Length >= MinimumLetters
            && simplifiedText.Contains(letters, StringComparison.Ordinal);
    }

    public static string Simplify(string text)
    {
        var letters = new StringBuilder(text.Length);
        foreach (var character in text.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant))
        {
            var accent = Accented.IndexOf(character, StringComparison.Ordinal);
            letters.Append(accent < 0 ? character : Plain[accent]);
        }
        return letters.ToString();
    }
}
