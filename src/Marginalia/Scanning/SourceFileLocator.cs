using Marginalia.Configuration;
using Microsoft.Extensions.Options;

namespace Marginalia.Scanning;

/// <summary>
/// Walks a directory tree for C# files, pruning excluded directories and generated files
/// as configured by <see cref="ScanOptions"/>.
/// </summary>
public sealed class SourceFileLocator : ISourceFileLocator
{
    private readonly ScanOptions _options;

    public SourceFileLocator(IOptions<ScanOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
    }

    public IReadOnlyList<string> Locate(string rootPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootPath);

        var excludedDirectories = new HashSet<string>(_options.ExcludedDirectories, StringComparer.OrdinalIgnoreCase);
        var results = new List<string>();
        var pending = new Stack<string>();
        pending.Push(rootPath);

        while (pending.Count > 0)
        {
            var directory = pending.Pop();

            foreach (var child in SafeEnumerate(() => Directory.EnumerateDirectories(directory)))
            {
                if (!excludedDirectories.Contains(Path.GetFileName(child)))
                {
                    pending.Push(child);
                }
            }

            foreach (var file in SafeEnumerate(() => Directory.EnumerateFiles(directory, "*.cs")))
            {
                if (!IsExcludedFile(file))
                {
                    results.Add(file);
                }
            }
        }

        results.Sort(StringComparer.Ordinal);
        return results;
    }

    private bool IsExcludedFile(string file) =>
        _options.ExcludedFileSuffixes.Any(suffix => file.EndsWith(suffix, StringComparison.OrdinalIgnoreCase));

    private static List<string> SafeEnumerate(Func<IEnumerable<string>> enumerate)
    {
        try
        {
            // Materialise inside the try so directory-access failures surface here, not mid-iteration.
            return enumerate().ToList();
        }
        catch (UnauthorizedAccessException)
        {
            return [];
        }
        catch (DirectoryNotFoundException)
        {
            return [];
        }
    }
}
