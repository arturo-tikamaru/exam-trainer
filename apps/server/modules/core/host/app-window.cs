using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace ExamTrainer.Core.Host;

public static class AppWindow
{
    private const int RestartChecks = 50;
    private static readonly TimeSpan RestartPause = TimeSpan.FromMilliseconds(200);
    private static readonly string[] Browsers =
    [
        @"Microsoft\Edge\Application\msedge.exe",
        @"Google\Chrome\Application\chrome.exe",
    ];

    public static void Open(int port)
    {
        if (!OperatingSystem.IsWindows())
            return;
        var address = $"http://127.0.0.1:{port}/";
        Environment.SpecialFolder[] folders =
        [
            Environment.SpecialFolder.ProgramFilesX86,
            Environment.SpecialFolder.ProgramFiles,
        ];
        var browser = Browsers
            .SelectMany(path => folders.Select(folder => Path.Combine(Environment.GetFolderPath(folder), path)))
            .FirstOrDefault(File.Exists);
        Process.Start(
            browser is null
                ? new ProcessStartInfo(address) { UseShellExecute = true }
                : new ProcessStartInfo(browser, $"--app={address}")
        );
    }

    public static bool IsPortFree(int port)
    {
        using var listener = new TcpListener(IPAddress.Loopback, port);
        try
        {
            listener.Start();
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    public static async Task WaitForPortAsync(int port)
    {
        for (var check = 0; check < RestartChecks && !IsPortFree(port); check++)
            await Task.Delay(RestartPause);
    }
}
