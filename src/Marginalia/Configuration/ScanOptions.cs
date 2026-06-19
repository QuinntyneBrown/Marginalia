namespace Marginalia.Configuration;

/// <summary>
/// Tunable settings that shape how a scan discovers source files and names its output,
/// supplied through the standard options pattern (<see cref="Microsoft.Extensions.Options.IOptions{TOptions}"/>).
/// </summary>
public sealed class ScanOptions
{
    /// <summary>Directory names skipped entirely while walking the tree (matched case-insensitively).</summary>
    public IList<string> ExcludedDirectories { get; set; } = new List<string>
    {
        "bin", "obj", ".git", ".vs", ".vscode", ".idea", "node_modules", "artifacts", "TestResults",
    };

    /// <summary>File-name suffixes treated as generated noise and left out of the inventory.</summary>
    public IList<string> ExcludedFileSuffixes { get; set; } = new List<string>
    {
        ".g.cs", ".g.i.cs", ".Designer.cs",
    };

    /// <summary>Default file name used when no explicit output path is supplied.</summary>
    public string DefaultOutputFileName { get; set; } = "code-inventory.md";
}
