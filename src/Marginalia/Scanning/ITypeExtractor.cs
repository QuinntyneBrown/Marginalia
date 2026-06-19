namespace Marginalia.Scanning;

/// <summary>Extracts the type declarations contained in a single C# source document.</summary>
public interface ITypeExtractor
{
    /// <summary>
    /// Parses <paramref name="sourceText"/> and returns every type it declares.
    /// </summary>
    /// <param name="sourceText">The full text of a C# document.</param>
    /// <param name="displayPath">Path recorded against each result, relative to the scanned root.</param>
    IReadOnlyList<TypeEntry> Extract(string sourceText, string displayPath);
}
