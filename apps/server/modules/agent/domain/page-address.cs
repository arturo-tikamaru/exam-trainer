using System.Net;

namespace ExamTrainer.Agent.Domain;

public static class PageAddress
{
    private static readonly string[] LocalEndings =
    [
        ".local", ".localhost", ".internal", ".lan", ".home", ".arpa",
    ];

    public static Uri? Parse(string address)
    {
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri))
            return null;
        var isPlainHttps = uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && uri.UserInfo == "";
        return isPlainHttps && IsPublicName(uri.IdnHost) ? uri : null;
    }

    private static bool IsPublicName(string host)
    {
        var lastLabel = host[(host.LastIndexOf('.') + 1)..];
        return host.Contains('.', StringComparison.Ordinal)
            && !IPAddress.TryParse(host, out _)
            && lastLabel.Length > 1
            && char.IsAsciiLetter(lastLabel[0])
            && !LocalEndings.Any(ending => host.EndsWith(ending, StringComparison.OrdinalIgnoreCase));
    }
}
