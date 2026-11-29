using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

internal static class GallerySync
{
    private static int Main()
    {
        string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
        string script = Path.Combine(appDirectory, "HubbleNebulae.ps1");
        string powershell = Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
        var startInfo = new ProcessStartInfo(powershell,
            "-NoProfile -NonInteractive -ExecutionPolicy RemoteSigned -File \"" + script + "\" -Action Sync -DataDirectory .")
        {
            WorkingDirectory = Path.GetFullPath(Path.Combine(appDirectory, "..")),
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using (var process = Process.Start(startInfo))
            {
                process.WaitForExit();
                return process.ExitCode;
            }
        }
        catch (Win32Exception ex)
        {
            return ex.NativeErrorCode;
        }
    }
}
