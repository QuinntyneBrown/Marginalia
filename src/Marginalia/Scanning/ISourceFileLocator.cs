namespace Marginalia.Scanning;

/// <summary>Discovers the C# source files that make up a scan.</summary>
public interface ISourceFileLocator
{
    /// <summary>
    /// Returns the absolute paths of every relevant <c>.cs</c> file beneath <paramref name="rootPath"/>,
    /// in a stable, deterministic order.
    /// </summary>
    IReadOnlyList<string> Locate(string rootPath);
}
