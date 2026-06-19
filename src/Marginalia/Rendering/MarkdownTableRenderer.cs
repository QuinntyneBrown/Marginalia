using System.Text;
using Marginalia.Scanning;

namespace Marginalia.Rendering;

/// <summary>
/// Renders the inventory as a single Markdown table, sorted for stable diffs, with an
/// empty <c>Notes</c> column left open for reviewers to fill in.
/// </summary>
public sealed class MarkdownTableRenderer : IMarkdownRenderer
{
    private const string GlobalNamespaceLabel = "(global)";
    private const char Lf = '\n';

    public string Render(string title, IReadOnlyList<TypeEntry> entries)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(entries);

        var builder = new StringBuilder();
        builder.Append("# ").Append(title.Trim()).Append(Lf).Append(Lf);

        if (entries.Count == 0)
        {
            builder.Append("_No types were found._").Append(Lf);
            return builder.ToString();
        }

        builder.Append("| Type | Kind | Namespace | File | Notes |").Append(Lf);
        builder.Append("| --- | --- | --- | --- | --- |").Append(Lf);

        foreach (var entry in Order(entries))
        {
            var @namespace = string.IsNullOrEmpty(entry.Namespace)
                ? GlobalNamespaceLabel
                : Code(entry.Namespace);

            builder
                .Append("| ").Append(Code(entry.Name))
                .Append(" | ").Append(EscapeCell(entry.Kind))
                .Append(" | ").Append(@namespace)
                .Append(" | ").Append(Code(entry.RelativePath))
                .Append(" |  |").Append(Lf);
        }

        return builder.ToString();
    }

    private static IEnumerable<TypeEntry> Order(IReadOnlyList<TypeEntry> entries) => entries
        .OrderBy(entry => entry.Namespace, StringComparer.Ordinal)
        .ThenBy(entry => entry.RelativePath, StringComparer.Ordinal)
        .ThenBy(entry => entry.Name, StringComparer.Ordinal)
        .ThenBy(entry => entry.Kind, StringComparer.Ordinal);

    private static string Code(string value) => "`" + EscapeCell(value) + "`";

    private static string EscapeCell(string value) => value.Replace("|", "\\|");
}
