namespace Marginalia.Scanning;

/// <summary>
/// A single type declaration discovered in the source tree.
/// </summary>
/// <param name="Name">Simple (or nested, dotted) type name including any generic parameters.</param>
/// <param name="Kind">Declaration kind: <c>class</c>, <c>interface</c>, <c>enum</c>, <c>struct</c>, <c>record</c>, <c>record struct</c> or <c>delegate</c>.</param>
/// <param name="Namespace">Declaring namespace, or the empty string for the global namespace.</param>
/// <param name="RelativePath">Forward-slash path of the declaring file, relative to the scanned root.</param>
public sealed record TypeEntry(string Name, string Kind, string Namespace, string RelativePath);
