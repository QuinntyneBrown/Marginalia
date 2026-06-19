using Marginalia.Configuration;
using Marginalia.Output;
using Marginalia.Rendering;
using Marginalia.Scanning;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Marginalia.Application;

/// <summary>
/// The orchestrator. It owns the workflow but delegates every concrete step to a focused
/// collaborator, so each step can vary — and be tested — independently.
/// </summary>
public sealed class ScanService : IScanService
{
    private readonly ISourceFileLocator _locator;
    private readonly ITypeExtractor _extractor;
    private readonly IMarkdownRenderer _renderer;
    private readonly IReportWriter _writer;
    private readonly IClipboardService _clipboard;
    private readonly IEditorLauncher _editor;
    private readonly ScanOptions _options;
    private readonly ILogger<ScanService> _logger;

    public ScanService(
        ISourceFileLocator locator,
        ITypeExtractor extractor,
        IMarkdownRenderer renderer,
        IReportWriter writer,
        IClipboardService clipboard,
        IEditorLauncher editor,
        IOptions<ScanOptions> options,
        ILogger<ScanService> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        _locator = locator;
        _extractor = extractor;
        _renderer = renderer;
        _writer = writer;
        _clipboard = clipboard;
        _editor = editor;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<ScanResult> RunAsync(ScanRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (root, title) = Resolve(request);
        _logger.LogInformation("Scanning {Root}", root);

        var files = _locator.Locate(root);
        _logger.LogInformation("Found {FileCount} source file(s).", files.Count);

        var entries = await CollectTypesAsync(root, files, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Catalogued {TypeCount} type(s).", entries.Count);

        var markdown = _renderer.Render(title, entries);

        var outputPath = request.OutputPath ?? Path.Combine(Environment.CurrentDirectory, _options.DefaultOutputFileName);
        var writtenPath = await _writer.WriteAsync(markdown, outputPath, cancellationToken).ConfigureAwait(false);
        _logger.LogInformation("Wrote report to {Path}.", writtenPath);

        if (request.CopyToClipboard)
        {
            await CopyAsync(markdown, cancellationToken).ConfigureAwait(false);
        }

        if (request.OpenInEditor)
        {
            Open(writtenPath);
        }

        return new ScanResult(writtenPath, entries.Count, files.Count);
    }

    private async Task<List<TypeEntry>> CollectTypesAsync(
        string root,
        IReadOnlyList<string> files,
        CancellationToken cancellationToken)
    {
        var entries = new List<TypeEntry>();

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string text;
            try
            {
                text = await File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false);
            }
            catch (IOException exception)
            {
                _logger.LogWarning("Skipping {File}: {Message}", file, exception.Message);
                continue;
            }

            var relativePath = NormalizePath(Path.GetRelativePath(root, file));
            entries.AddRange(_extractor.Extract(text, relativePath));
        }

        return entries;
    }

    private async Task CopyAsync(string markdown, CancellationToken cancellationToken)
    {
        if (await _clipboard.TryCopyAsync(markdown, cancellationToken).ConfigureAwait(false))
        {
            _logger.LogInformation("Copied the report to the clipboard.");
        }
        else
        {
            _logger.LogWarning("Clipboard is unavailable; skipped copy.");
        }
    }

    private void Open(string path)
    {
        if (_editor.TryOpen(path))
        {
            _logger.LogInformation("Opening the report in VS Code.");
        }
        else
        {
            _logger.LogWarning("Could not open VS Code; is the 'code' command on your PATH?");
        }
    }

    private static (string Root, string Title) Resolve(ScanRequest request)
    {
        var fullPath = Path.GetFullPath(request.Path);

        string root;
        string? fileTitle = null;

        if (Directory.Exists(fullPath))
        {
            root = fullPath;
        }
        else if (File.Exists(fullPath))
        {
            root = Path.GetDirectoryName(fullPath) ?? Environment.CurrentDirectory;
            fileTitle = Path.GetFileNameWithoutExtension(fullPath);
        }
        else
        {
            throw new DirectoryNotFoundException($"Path not found: {fullPath}");
        }

        var title = request.Title ?? fileTitle ?? DeriveTitle(root);
        return (root, title);
    }

    private static string DeriveTitle(string root)
    {
        foreach (var pattern in new[] { "*.slnx", "*.sln", "*.csproj" })
        {
            // Order for determinism when a folder holds more than one match (EnumerateFiles is unordered).
            var match = Directory.EnumerateFiles(root, pattern).Order(StringComparer.Ordinal).FirstOrDefault();
            if (match is not null)
            {
                return Path.GetFileNameWithoutExtension(match);
            }
        }

        return new DirectoryInfo(root).Name;
    }

    private static string NormalizePath(string path) => path.Replace('\\', '/');
}
