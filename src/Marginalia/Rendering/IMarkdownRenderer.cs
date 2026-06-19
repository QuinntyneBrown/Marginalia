using Marginalia.Scanning;

namespace Marginalia.Rendering;

/// <summary>Renders a set of discovered types into a Markdown document.</summary>
public interface IMarkdownRenderer
{
    /// <summary>Builds the Markdown body for <paramref name="entries"/> under the given <paramref name="title"/>.</summary>
    string Render(string title, IReadOnlyList<TypeEntry> entries);
}
