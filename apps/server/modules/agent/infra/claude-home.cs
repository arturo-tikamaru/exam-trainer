namespace ExamTrainer.Agent.Infra;

public static class ClaudeHome
{
    public static void Prepare(string claudePath)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "claude");
        if (!claudePath.StartsWith(folder, StringComparison.OrdinalIgnoreCase))
            return;
        Environment.SetEnvironmentVariable("CLAUDE_CONFIG_DIR", Path.Combine(folder, "config"));
        Environment.SetEnvironmentVariable("DISABLE_AUTOUPDATER", "1");
    }
}
