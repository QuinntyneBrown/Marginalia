using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Marginalia.Output;

/// <summary>
/// Copies text to the clipboard by piping it to the platform's native clipboard utility
/// (<c>clip</c>, <c>pbcopy</c>, or one of the common X11/Wayland tools).
/// </summary>
public sealed class ClipboardService : IClipboardService
{
    private readonly ILogger<ClipboardService> _logger;

    public ClipboardService(ILogger<ClipboardService> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public async Task<bool> TryCopyAsync(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);

        // Windows `clip` reads UTF-16LE independent of the console code page; the Unix tools expect UTF-8.
        // Either way, pin the encoding so the clipboard matches the UTF-8 file byte-for-byte (sans newline).
        Encoding inputEncoding = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
            ? new UnicodeEncoding(bigEndian: false, byteOrderMark: false)
            : new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        foreach (var (fileName, arguments) in Providers())
        {
            try
            {
                var startInfo = new ProcessStartInfo(fileName)
                {
                    RedirectStandardInput = true,
                    StandardInputEncoding = inputEncoding,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                foreach (var argument in arguments)
                {
                    startInfo.ArgumentList.Add(argument);
                }

                using var process = Process.Start(startInfo);
                if (process is null)
                {
                    continue;
                }

                await process.StandardInput.WriteAsync(text.AsMemory(), cancellationToken).ConfigureAwait(false);
                process.StandardInput.Close();
                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);

                if (process.ExitCode == 0)
                {
                    return true;
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _logger.LogDebug(exception, "Clipboard provider '{Provider}' was unavailable.", fileName);
            }
        }

        return false;
    }

    private static IEnumerable<(string FileName, string[] Arguments)> Providers()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            yield return ("clip", []);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            yield return ("pbcopy", []);
        }
        else
        {
            yield return ("wl-copy", []);
            yield return ("xclip", ["-selection", "clipboard"]);
            yield return ("xsel", ["--clipboard", "--input"]);
        }
    }
}
