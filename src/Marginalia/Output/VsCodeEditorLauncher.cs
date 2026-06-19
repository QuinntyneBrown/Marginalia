using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;

namespace Marginalia.Output;

/// <summary>Opens a file in Visual Studio Code via the <c>code</c> command on the user's PATH.</summary>
public sealed class VsCodeEditorLauncher : IEditorLauncher
{
    private readonly ILogger<VsCodeEditorLauncher> _logger;

    public VsCodeEditorLauncher(ILogger<VsCodeEditorLauncher> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public bool TryOpen(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        try
        {
            var startInfo = new ProcessStartInfo
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            };

            // On Windows the launcher is `code.cmd`; routing through cmd resolves it reliably from PATH.
            // Quote the path ourselves so cmd keeps it as one token even with spaces or metacharacters
            // such as '&' (a Windows path can never contain a literal double quote).
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = $"/c code \"{path}\"";
            }
            else
            {
                startInfo.FileName = "code";
                startInfo.ArgumentList.Add(path);
            }

            using var process = Process.Start(startInfo);
            return process is not null;
        }
        catch (Exception exception)
        {
            _logger.LogDebug(exception, "Could not launch VS Code for '{Path}'.", path);
            return false;
        }
    }
}
