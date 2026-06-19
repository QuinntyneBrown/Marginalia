namespace Marginalia.Application;

/// <summary>Coordinates a full scan: discover, extract, render, write, copy and open.</summary>
public interface IScanService
{
    Task<ScanResult> RunAsync(ScanRequest request, CancellationToken cancellationToken = default);
}

/// <summary>Inputs for a single scan.</summary>
/// <param name="Path">Directory, project, or solution file to scan.</param>
/// <param name="OutputPath">Explicit output path, or <c>null</c> to use the configured default.</param>
/// <param name="Title">Explicit document heading, or <c>null</c> to derive one.</param>
/// <param name="CopyToClipboard">Whether to copy the rendered Markdown to the clipboard.</param>
/// <param name="OpenInEditor">Whether to open the written file in VS Code.</param>
public sealed record ScanRequest(
    string Path,
    string? OutputPath,
    string? Title,
    bool CopyToClipboard,
    bool OpenInEditor);

/// <summary>Outcome of a scan.</summary>
/// <param name="OutputPath">Absolute path of the file that was written.</param>
/// <param name="TypeCount">Number of types catalogued.</param>
/// <param name="FileCount">Number of source files scanned.</param>
public sealed record ScanResult(string OutputPath, int TypeCount, int FileCount);
