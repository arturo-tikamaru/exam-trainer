using System.Diagnostics;
using System.Text;

namespace ExamTrainer.Agent.Infra;

public sealed record ProcessOutput(string Printed, string Complaints);

public sealed class ProcessStoppedException(ProcessOutput partial, CancellationToken cancellation)
    : OperationCanceledException(cancellation)
{
    public ProcessOutput Partial { get; } = partial;
}

public static class ProcessRunner
{
    private static readonly TimeSpan LastWords = TimeSpan.FromSeconds(3);
    private static readonly HashSet<string> Inherited = new(StringComparer.OrdinalIgnoreCase)
    {
        "APPDATA", "CLAUDE_CONFIG_DIR", "COMSPEC", "DISABLE_AUTOUPDATER", "DOTNET_ROOT", "HOME", "LANG", "LOCALAPPDATA", "LOGNAME",
        "PATH", "PATHEXT", "PROGRAMDATA", "PROGRAMFILES", "SYSTEMDRIVE", "SYSTEMROOT", "TEMP",
        "TMP", "TMPDIR", "USER", "USERNAME", "USERPROFILE", "WINDIR",
    };

    public static async Task<ProcessOutput> RunAsync(
        string command,
        IEnumerable<string> arguments,
        string folder,
        string input,
        CancellationToken cancellation
    )
    {
        var start = new ProcessStartInfo(command, arguments)
        {
            WorkingDirectory = folder,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false),
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            CreateNoWindow = true,
        };
        foreach (var name in start.Environment.Keys.Where(name => !Inherited.Contains(name)).ToList())
            start.Environment.Remove(name);
        using var process = Process.Start(start) ?? throw new InvalidOperationException(command);
        var printed = process.StandardOutput.ReadToEndAsync(CancellationToken.None);
        var complaints = process.StandardError.ReadToEndAsync(CancellationToken.None);
        try
        {
            await process.StandardInput.WriteAsync(input.AsMemory(), cancellation);
            process.StandardInput.Close();
            await process.WaitForExitAsync(cancellation);
            return new(await printed, await complaints);
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            var all = Task.WhenAll(printed, complaints);
            await Task.WhenAny(all, Task.Delay(LastWords, CancellationToken.None));
            var partial = all.IsCompletedSuccessfully ? new ProcessOutput(all.Result[0], all.Result[1]) : new("", "");
            throw new ProcessStoppedException(partial, cancellation);
        }
    }
}
