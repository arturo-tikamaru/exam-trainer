using System.Runtime.InteropServices;
using ExamTrainer;
using ExamTrainer.Agent;
using ExamTrainer.Agent.Infra;
using ExamTrainer.Core;
using ExamTrainer.Core.Host;
using ExamTrainer.Core.Logging;
using ExamTrainer.Study;
using ExamTrainer.Study.Presentation;
using ExamTrainer.Updates;
using ExamTrainer.Updates.Infra;
using ExamTrainer.Updates.Presentation;

const string DevelopmentHost = "127.0.0.1:5317";
const string ContentPolicy =
    "default-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; "
    + "font-src 'self' data:; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";

var settings = AppSettings.Load();
ClaudeHome.Prepare(settings.ClaudePath);
if (args is [ClaudeArguments.WebToolsCommand])
{
    await AgentModule.RunWebToolsAsync(settings);
    return;
}

var isRestart = args is [ProgramInstaller.RestartCommand];
if (isRestart)
    await AppWindow.WaitForPortAsync(settings.Port);
if (!AppWindow.IsPortFree(settings.Port))
{
    AppWindow.Open(settings.Port);
    return;
}

var builder = WebApplication.CreateSlimBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.WebHost.ConfigureKestrel(kestrel => kestrel.ListenLocalhost(settings.Port));
builder.Services.ConfigureHttpJsonOptions(http =>
{
    http.SerializerOptions.TypeInfoResolverChain.Insert(0, JsonContext.Default);
    http.SerializerOptions.AllowOutOfOrderMetadataProperties = true;
});
builder
    .Services.AddSingleton(settings)
    .AddSingleton(TimeProvider.System)
    .AddSingleton<ActivityLog>()
    .AddSingleton<ILoggerProvider, ServerErrors>()
    .AddAgent()
    .AddStudy()
    .AddUpdates();

var app = builder.Build();
var log = app.Services.GetRequiredService<ActivityLog>();
AppDomain.CurrentDomain.UnhandledException += (_, crash) => log.Error("crash", $"{crash.ExceptionObject}");
TaskScheduler.UnobservedTaskException += (_, lost) => log.Error("crash", $"{lost.Exception}");
log.Note("start", $"{(isRestart ? "After an update" : "Opened")}, {RuntimeInformation.OSDescription}");
string[] allowedHosts = [$"127.0.0.1:{settings.Port}", DevelopmentHost];
app.Use(
    async (context, next) =>
    {
        if (!TrustedRequests.IsTrusted(context.Request, allowedHosts))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        context.Response.Headers.ContentSecurityPolicy = ContentPolicy;
        context.Response.Headers.XContentTypeOptions = "nosniff";
        await next(context);
    }
);
app.MapStudy();
app.MapUpdates();
app.MapLogs();
app.MapGet("/{**path}", (string? path) => Screens.Find(path));
if (!isRestart)
    app.Lifetime.ApplicationStarted.Register(() => AppWindow.Open(settings.Port));
await app.RunAsync();
